using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.Models.Financeiro;
using SI_Bianca_Franca_2026.Repositories.Financeiro;
using SI_Bianca_Franca_2026.Services.App;

namespace SI_Bianca_Franca_2026.Services.Financeiro
{
    /// <summary>
    /// Contas a pagar: consulta e baixa (pagamento). As contas são geradas e canceladas
    /// pela NF-e de entrada (NfeEntradaService), dentro da transação da nota.
    /// </summary>
    public class ContasPagarService
    {
        private readonly ContasPagarRepository _repository;
        private readonly IAppContextService _appContext;

        public ContasPagarService(ContasPagarRepository repository, IAppContextService appContext)
        {
            _repository = repository;
            _appContext = appContext;
        }

        public async Task<List<ContasPagar>> ListarTudo(FiltroBaseDto filtro)
            => await _repository.ListarAsync(filtro);

        public async Task<ContasPagar?> Pesquisar(int id)
            => await _repository.PesquisarAsync(id);

        /// <summary>
        /// Sugere desconto, juros e multa pela condição de pagamento da conta:
        /// - pago até o vencimento: desconto (% da condição sobre o valor original);
        /// - pago depois do vencimento: multa (% fixo) + juros (% ao mês, proporcional aos dias de atraso).
        /// </summary>
        public static (decimal Desconto, decimal Juros, decimal Multa) CalcularEncargos(
            ContasPagar conta, DateTime dataPagamento)
        {
            if (dataPagamento.Date <= conta.DataVencimento.Date)
            {
                var desconto = Math.Round(conta.ValorOriginal * conta.DescontoPercentual / 100, 2,
                    MidpointRounding.AwayFromZero);
                return (desconto, 0, 0);
            }

            var diasAtraso = (dataPagamento.Date - conta.DataVencimento.Date).Days;
            var multa = Math.Round(conta.ValorOriginal * conta.MultaPercentual / 100, 2,
                MidpointRounding.AwayFromZero);
            var juros = Math.Round(conta.ValorOriginal * conta.JurosPercentual / 100 / 30 * diasAtraso, 2,
                MidpointRounding.AwayFromZero);
            return (0, juros, multa);
        }

        /// <summary>
        /// Registra um pagamento. Se o total pago chegar ao valor da conta, ela fica PAGA;
        /// senão, fica PARCIAL e pode receber outra baixa depois.
        /// </summary>
        public async Task Baixar(int id, DateTime dataPagamento, decimal valorPagoAgora,
            decimal desconto, decimal juros, decimal multa, string? observacao)
        {
            var conta = await _repository.PesquisarAsync(id)
                ?? throw new Exception("Conta não encontrada.");

            if (!conta.Ativo || conta.Status == "CANCELADO")
                throw new Exception("Esta conta está cancelada.");
            if (conta.Status == "PAGO")
                throw new Exception("Esta conta já está paga.");
            if (dataPagamento.Date > DateTime.Today)
                throw new Exception("A data do pagamento não pode ser futura.");
            if (valorPagoAgora <= 0)
                throw new Exception("Informe o valor pago.");
            if (desconto < 0 || juros < 0 || multa < 0)
                throw new Exception("Desconto, juros e multa não podem ser negativos.");

            var valorTotal = conta.ValorOriginal - desconto + juros + multa;
            if (valorTotal <= 0)
                throw new Exception("O desconto não pode ser maior que o valor da conta.");

            var totalPago = conta.ValorPago + valorPagoAgora;
            if (totalPago > valorTotal)
                throw new Exception($"O valor pago ultrapassa o valor da conta. Restante a pagar: R$ {(valorTotal - conta.ValorPago):N2}.");

            conta.DataPagamento = dataPagamento.Date;
            conta.ValorDesconto = desconto;
            conta.ValorJuros = juros;
            conta.ValorMulta = multa;
            conta.ValorTotal = valorTotal;
            conta.ValorPago = totalPago;
            conta.Status = totalPago == valorTotal ? "PAGO" : "PARCIAL";
            conta.Observacao = string.IsNullOrWhiteSpace(observacao) ? conta.Observacao : observacao.Trim().ToUpperInvariant();
            conta.DataUltimaAlteracao = DateTime.Now;
            conta.IdUsuarioUltimaAlteracao = _appContext.IdUsuarioAtual;

            await _repository.BaixarAsync(conta);
        }

        /// <summary>Desfaz a baixa (pagamento lançado errado): a conta volta a ficar pendente.</summary>
        public async Task EstornarBaixa(int id)
        {
            var conta = await _repository.PesquisarAsync(id)
                ?? throw new Exception("Conta não encontrada.");

            if (conta.Status is not ("PAGO" or "PARCIAL"))
                throw new Exception("Só é possível estornar contas pagas ou pagas parcialmente.");

            await _repository.EstornarBaixaAsync(id, _appContext.IdUsuarioAtual);
        }
    }
}
