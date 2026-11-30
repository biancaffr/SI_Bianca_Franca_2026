using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.NfeEntrada;
using SI_Bianca_Franca_2026.Models.Financeiro;
using SI_Bianca_Franca_2026.Models.NfeEntrada;
using SI_Bianca_Franca_2026.Repositories.Financeiro;
using SI_Bianca_Franca_2026.Repositories.NfeEntrada;
using SI_Bianca_Franca_2026.Repositories.Pessoa;
using SI_Bianca_Franca_2026.Repositories.Produto;
using SI_Bianca_Franca_2026.Services.App;

namespace SI_Bianca_Franca_2026.Services.NfeEntrada
{
    public class NfeEntradaService
    {
        private readonly NfeEntradaRepository _repository;
        private readonly ProdutosRepository _produtosRepository;
        private readonly CondicoesPagamentosRepository _condicoesRepository;
        private readonly ContasPagarRepository _contasPagarRepository;
        private readonly FornecedoresRepository _fornecedoresRepository;
        private readonly IAppContextService _appContext;

        public NfeEntradaService(
            NfeEntradaRepository repository,
            ProdutosRepository produtosRepository,
            CondicoesPagamentosRepository condicoesRepository,
            ContasPagarRepository contasPagarRepository,
            FornecedoresRepository fornecedoresRepository,
            IAppContextService appContext)
        {
            _repository = repository;
            _produtosRepository = produtosRepository;
            _condicoesRepository = condicoesRepository;
            _contasPagarRepository = contasPagarRepository;
            _fornecedoresRepository = fornecedoresRepository;
            _appContext = appContext;
        }

        /// <summary>
        /// Custo médio ponderado: (saldo x custo médio atual + qtde x custo unitário) / (saldo + qtde).
        /// Saldo negativo é tratado como zero.
        /// </summary>
        public static decimal CalcularCustoMedio(
            decimal saldo, decimal custoMedioAtual, decimal quantidade, decimal custoUnitario)
        {
            saldo = Math.Max(0, saldo);
            var novoSaldo = saldo + quantidade;
            if (novoSaldo <= 0) return 0;
            return Math.Round((saldo * custoMedioAtual + quantidade * custoUnitario) / novoSaldo, 6);
        }

        public async Task<List<NfeEntradas>> ListarTudo(FiltroBaseDto filtro)
            => await _repository.ListarAsync(filtro);

        public async Task<NfeEntradas?> Pesquisar(
            string numero, string modelo, string serie, int idFornecedor)
            => await _repository.PesquisarAsync(numero, modelo, serie, idFornecedor);

        public async Task<bool> ChaveExiste(
            string numero, string modelo, string serie, int idFornecedor)
            => await _repository.ChaveExisteAsync(numero, modelo, serie, idFornecedor);

        public async Task<List<ParcelaVisualizacaoDTO>> GerarParcelasVisualizacao(
    int idCondicao, decimal valorTotal, DateTime dataEmissao)
        {
            var condicao = await _condicoesRepository.PesquisarAsync(idCondicao);
            if (condicao is null || !condicao.Parcelas.Any()) return new();

            var parcelas = new List<ParcelaVisualizacaoDTO>();
            var ordenadas = condicao.Parcelas.OrderBy(x => x.NumeroParcela).ToList();
            int total = ordenadas.Count;

            // Rateio proporcional ao percentual cadastrado na condição de pagamento.
            // 1) Tenta o arredondamento normal de cada parcela. Se a soma já fecha com o total
            //    (ex.: R$ 30,00 em 3x -> 10,00 / 10,00 / 10,00), usa esses valores.
            var totalNota = Math.Round(valorTotal, 2, MidpointRounding.AwayFromZero);
            var exatos = ordenadas.Select(p => totalNota * p.Percentual / 100).ToList();
            var valores = exatos.Select(v => Math.Round(v, 2, MidpointRounding.AwayFromZero)).ToList();

            // 2) Só quando NÃO fecha: cada parcela recebe o valor TRUNCADO nos centavos
            //    e os centavos que sobram vão para a(s) parcela(s) de maior percentual (abaixo).
            if (valores.Sum() != totalNota)
                valores = exatos.Select(v => Math.Floor(v * 100) / 100).ToList();

            // A sobra vai SOMENTE para a(s) parcela(s) de MAIOR percentual da condição.
            // Parcelas com o mesmo percentual ficam com o mesmo valor (ex.: 33,3333 / 33,3333 / 33,3334
            // -> só a de 33,3334 recebe a sobra). Se houver mais de uma com o maior percentual,
            // a sobra é dividida entre elas, centavo a centavo, a partir da primeira.
            var centavosRestantes = (int)Math.Round((totalNota - valores.Sum()) * 100);
            var maiorPercentual = ordenadas.Max(x => x.Percentual);
            var recebemSobra = Enumerable.Range(0, total)
                .Where(i => ordenadas[i].Percentual == maiorPercentual)
                .ToList();
            for (int k = 0; k < centavosRestantes; k++)
                valores[recebemSobra[k % recebemSobra.Count]] += 0.01m;

            for (int i = 0; i < total; i++)
            {
                var p = ordenadas[i];
                parcelas.Add(new ParcelaVisualizacaoDTO
                {
                    Numero = p.NumeroParcela,
                    Total = total,
                    Vencimento = dataEmissao.AddDays(p.PrazoDias),
                    Valor = valores[i],
                    MetodoPagamento = p.OMetodoPagamento?.Metodo ?? string.Empty
                });
            }

            return parcelas;
        }

        /// <summary>
        /// Confirma a NF-e de entrada numa ÚNICA transação:
        /// grava a nota e os itens, dá entrada no estoque (saldo e custo médio do produto)
        /// e gera as contas a pagar. Se qualquer passo falhar, nada é gravado (rollback).
        /// </summary>
        public async Task Inserir(NfeEntradas entity, List<NfeEntradaItens> itens)
        {
            if (!itens.Any())
                throw new Exception("A nota deve ter ao menos um produto.");

            if (await _repository.ChaveExisteAsync(
                entity.Numero, entity.Modelo, entity.Serie, entity.IdFornecedor))
                throw new Exception("Já existe uma nota com essa chave.");

            // A condição de pagamento da nota é sempre a do cadastro do fornecedor
            var fornecedor = await _fornecedoresRepository.PesquisarAsync(entity.IdFornecedor)
                ?? throw new Exception("Fornecedor não encontrado.");
            if (fornecedor.IdCondicaoPagamento <= 0)
                throw new Exception("O fornecedor não tem condição de pagamento. Cadastre-a na tela de fornecedores.");
            entity.IdCondicaoPagamento = fornecedor.IdCondicaoPagamento;

            var agora = DateTime.Now;

            // Rateio de frete/seguro/outras por item proporcional ao valor total
            var totalItens = itens.Sum(i => i.ValorTotal);
            foreach (var item in itens)
            {
                var proporcao = totalItens > 0 ? item.ValorTotal / totalItens : 0;
                item.RateioFrete = Math.Round(entity.ValorFrete * proporcao, 6);
                item.RateioSeguro = Math.Round(entity.ValorSeguro * proporcao, 6);
                item.RateioOutras = Math.Round(entity.ValorOutrasDespesas * proporcao, 6);
                item.CustoFinal = Math.Round(
                    (item.ValorTotal + item.RateioFrete + item.RateioSeguro + item.RateioOutras)
                    / item.Quantidade, 6);

                item.NotaNumero = entity.Numero;
                item.NotaModelo = entity.Modelo;
                item.NotaSerie = entity.Serie;
                item.IdFornecedor = entity.IdFornecedor;
                item.DataCriacao = agora;
                item.DataUltimaAlteracao = agora;
            }

            entity.ValorProdutos = totalItens;
            entity.ValorTotal = totalItens + entity.ValorFrete
                + entity.ValorSeguro + entity.ValorOutrasDespesas - entity.ValorDesconto;
            entity.Observacao = entity.Observacao?.Trim().ToUpperInvariant();
            entity.Situacao = "CONFIRMADA";
            entity.DataCriacao = agora;
            entity.DataUltimaAlteracao = agora;
            entity.IdUsuarioUltimaAlteracao = _appContext.IdUsuarioAtual;
            entity.Ativo = true;

            // Contas a pagar: mesmas parcelas mostradas na tela (rateio pela condição)
            var contas = await MontarContasPagar(entity, agora);

            using var conexao = await _repository.AbrirConexaoAsync();
            using var transacao = await conexao.BeginTransactionAsync();
            try
            {
                // Estoque: lê saldo/custo médio travando o produto e calcula o custo médio ponderado
                var estoque = new Dictionary<int, (decimal Saldo, decimal CustoMedio)>();
                foreach (var item in itens)
                {
                    if (!estoque.TryGetValue(item.IdProduto, out var atual))
                        atual = await _produtosRepository.ObterEstoqueParaAtualizarAsync(
                            item.IdProduto, conexao, transacao);

                    item.CustoMedio = CalcularCustoMedio(
                        atual.Saldo, atual.CustoMedio, item.Quantidade, item.CustoFinal ?? 0);
                    estoque[item.IdProduto] = (atual.Saldo + item.Quantidade, item.CustoMedio.Value);
                }

                await _repository.InserirAsync(entity, conexao, transacao);
                await _repository.InserirItensAsync(itens, conexao, transacao);

                foreach (var (idProduto, novo) in estoque)
                    await _produtosRepository.AtualizarEstoqueAsync(
                        idProduto, novo.Saldo, novo.CustoMedio, conexao, transacao);

                if (contas.Any())
                    await _contasPagarRepository.InserirAsync(contas, conexao, transacao);

                await transacao.CommitAsync();
            }
            catch
            {
                await transacao.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// Cancela a NF-e numa ÚNICA transação: estorna o estoque, cancela as contas a pagar
        /// em aberto e marca a nota como cancelada. Não deixa cancelar se alguma conta já foi paga.
        /// </summary>
        public async Task Cancelar(
            string numero, string modelo, string serie, int idFornecedor)
        {
            var nota = await _repository.PesquisarAsync(numero, modelo, serie, idFornecedor)
                ?? throw new Exception("Nota não encontrada.");

            if (nota.Situacao == "CANCELADA")
                throw new Exception("Esta nota já está cancelada.");

            using var conexao = await _repository.AbrirConexaoAsync();
            using var transacao = await conexao.BeginTransactionAsync();
            try
            {
                if (await _contasPagarRepository.PossuiPagamentoPorNotaAsync(
                        numero, modelo, serie, idFornecedor, conexao, transacao))
                    throw new Exception("Esta nota possui contas a pagar já pagas e não pode ser cancelada.");

                // Estorno: tira a quantidade do saldo (o custo médio não muda na saída)
                var estoque = new Dictionary<int, (decimal Saldo, decimal CustoMedio)>();
                foreach (var item in nota.Itens)
                {
                    if (!estoque.TryGetValue(item.IdProduto, out var atual))
                        atual = await _produtosRepository.ObterEstoqueParaAtualizarAsync(
                            item.IdProduto, conexao, transacao);
                    estoque[item.IdProduto] = (Math.Max(0, atual.Saldo - item.Quantidade), atual.CustoMedio);
                }
                foreach (var (idProduto, novo) in estoque)
                    await _produtosRepository.AtualizarEstoqueAsync(
                        idProduto, novo.Saldo, novo.CustoMedio, conexao, transacao);

                await _contasPagarRepository.CancelarPorNotaAsync(
                    numero, modelo, serie, idFornecedor, _appContext.IdUsuarioAtual, conexao, transacao);

                await _repository.CancelarAsync(
                    numero, modelo, serie, idFornecedor, _appContext.IdUsuarioAtual, conexao, transacao);

                await transacao.CommitAsync();
            }
            catch
            {
                await transacao.RollbackAsync();
                throw;
            }
        }

        /// <summary>Uma conta a pagar por parcela da condição de pagamento da nota.</summary>
        private async Task<List<ContasPagar>> MontarContasPagar(NfeEntradas entity, DateTime agora)
        {
            if (!entity.IdCondicaoPagamento.HasValue) return new();

            var parcelas = await GerarParcelasVisualizacao(
                entity.IdCondicaoPagamento.Value, entity.ValorTotal, entity.DataEmissao);

            return parcelas.Select(p => new ContasPagar
            {
                NotaNumero = entity.Numero,
                NotaModelo = entity.Modelo,
                NotaSerie = entity.Serie,
                IdFornecedor = entity.IdFornecedor,
                IdCondicaoPagamento = entity.IdCondicaoPagamento,
                Descricao = $"NF-E Nº {entity.Numero} SÉRIE {entity.Serie} - PARCELA {p.Numero}/{p.Total}",
                NumeroParcela = p.Numero,
                TotalParcelas = p.Total,
                DataEmissao = entity.DataEmissao,
                DataVencimento = p.Vencimento,
                ValorOriginal = p.Valor,
                ValorTotal = p.Valor,
                Status = "PENDENTE",
                DataCriacao = agora,
                DataUltimaAlteracao = agora,
                IdUsuarioUltimaAlteracao = _appContext.IdUsuarioAtual,
                Ativo = true
            }).ToList();
        }
    }
}
