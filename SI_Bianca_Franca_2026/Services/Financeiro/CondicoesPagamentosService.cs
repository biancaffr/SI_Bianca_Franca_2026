using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.Models.Financeiro;
using SI_Bianca_Franca_2026.Models.Localizacao;
using SI_Bianca_Franca_2026.Repositories.Financeiro;
using SI_Bianca_Franca_2026.Services.App;
using SI_Bianca_Franca_2026.Services.Base;

namespace SI_Bianca_Franca_2026.Services.Financeiro
{
    public class CondicoesPagamentosService : PaiService<CondicoesPagamentos>
    {
        private readonly CondicoesPagamentosRepository _repository;

        public CondicoesPagamentosService(CondicoesPagamentosRepository repository, IAppContextService appContext)
            : base(appContext)
        {
            _repository = repository;
        }

        public async Task<List<CondicoesPagamentos>> ListarTudo(FiltroBaseDto filtro)
            => await _repository.ListarAsync(filtro);

        public async Task<CondicoesPagamentos?> Pesquisar(int id)
            => await _repository.PesquisarAsync(id);

        public async Task Inserir(CondicoesPagamentos entity, List<CondicoesPagamentosParcelas> parcelas)
        {
            NormalizarTextos(entity);

            bool existe = await _repository.ExisteCondicaoCadastradaAsync(entity.CondicaoPagamento);
            if (existe)
                throw new Exception("Já existe uma condição de pagamento cadastrada com esta descrição.");

            ValidarParcelas(parcelas);

            PreencherInsercao(entity);

            // Condição e parcelas na mesma transação: se uma parcela falhar, nada é gravado
            using var conexao = await _repository.AbrirConexaoAsync();
            using var transacao = await conexao.BeginTransactionAsync();
            try
            {
                int idGerado = await _repository.InserirAsync(entity, conexao, transacao);
                entity.Id = idGerado;

                PreencherInsercaoParcelas(parcelas, idGerado);
                await _repository.InserirParcelasAsync(idGerado, parcelas, conexao, transacao);

                await transacao.CommitAsync();
            }
            catch
            {
                await transacao.RollbackAsync();
                throw;
            }
        }

        public async Task Atualizar(CondicoesPagamentos entity, List<CondicoesPagamentosParcelas> parcelas)
        {
            NormalizarTextos(entity);

            bool existe = await _repository.ExisteCondicaoCadastradaAsync(entity.CondicaoPagamento, entity.Id);
            if (existe)
                throw new Exception("Já existe outra condição de pagamento cadastrada com esta descrição.");

            ValidarParcelas(parcelas);

            PreencherAtualizacao(entity);

            // Condição e parcelas na mesma transação: não fica condição sem parcelas
            using var conexao = await _repository.AbrirConexaoAsync();
            using var transacao = await conexao.BeginTransactionAsync();
            try
            {
                await _repository.AtualizarAsync(entity, conexao, transacao);

                await _repository.DeletarParcelasAsync(entity.Id, conexao, transacao);
                PreencherInsercaoParcelas(parcelas, entity.Id);
                await _repository.InserirParcelasAsync(entity.Id, parcelas, conexao, transacao);

                await transacao.CommitAsync();
            }
            catch
            {
                await transacao.RollbackAsync();
                throw;
            }
        }

        public async Task Desativar(int id)
            => await _repository.AlterarStatusAsync(id, false, _appContext.IdUsuarioAtual);

        public async Task Ativar(int id)
            => await _repository.AlterarStatusAsync(id, true, _appContext.IdUsuarioAtual);

        public async Task Remover(int id)
        {
            bool emUso = await _repository.EstaEmUsoAsync(id);
            if (emUso)
                throw new Exception("Esta condição não pode ser excluída pois está em uso.");
            await _repository.RemoverAsync(id);
        }

        private static void NormalizarTextos(CondicoesPagamentos e)
        {
            e.CondicaoPagamento = e.CondicaoPagamento.Trim().ToUpperInvariant();
        }

        private static void ValidarParcelas(List<CondicoesPagamentosParcelas> parcelas)
        {
            if (!parcelas.Any())
                throw new Exception("A condição de pagamento deve ter ao menos uma parcela.");

            var total = parcelas.Sum(p => p.Percentual);
            if (total != 100m)
                throw new Exception($"A soma dos percentuais deve totalizar exatamente 100%. Total atual: {total:0.####}%");
        }

        private void PreencherInsercaoParcelas(List<CondicoesPagamentosParcelas> parcelas, int idCondicao)
        {
            for (int i = 0; i < parcelas.Count; i++)
            {
                parcelas[i].IdCondicaoPagamento = idCondicao;
                parcelas[i].NumeroParcela = i + 1;
                parcelas[i].DataCriacao = DateTime.Now;
                parcelas[i].DataUltimaAlteracao = DateTime.Now;
                parcelas[i].IdUsuarioUltimaAlteracao = _appContext.IdUsuarioAtual;
                parcelas[i].Ativo = true;
            }
        }
    }
}