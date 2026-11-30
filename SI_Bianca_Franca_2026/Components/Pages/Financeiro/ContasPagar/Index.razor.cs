using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.Components.Shared;
using SI_Bianca_Franca_2026.Components.Shared.Modais.Financeiro;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.Models.Financeiro;
using SI_Bianca_Franca_2026.Services.Financeiro;
using System.Globalization;

namespace SI_Bianca_Franca_2026.Components.Pages.Financeiro.ContasPagar;

/// <summary>
/// Contas a pagar: as contas são geradas ao confirmar a NF-e de entrada e canceladas ao
/// cancelar a nota. Aqui só se consulta e registra a baixa (pagamento) ou o estorno dela.
/// </summary>
public partial class Index
{
    [Inject] private ContasPagarService ContasPagarService { get; set; } = default!;

    private List<Models.Financeiro.ContasPagar>? _contas;
    private FiltroBaseDto _filtro = new();
    private ContasPagarModal _modalBaixa = default!;
    private ModalConfirmacao _modalConfirmacao = default!;
    private Models.Financeiro.ContasPagar? _contaEstorno;
    private string _erro = string.Empty;

    private static readonly CultureInfo _ptBR = CultureInfo.GetCultureInfo("pt-BR");

    private decimal TotalEmAberto => _contas?
        .Where(c => c.Status is "PENDENTE" or "PARCIAL")
        .Sum(c => c.ValorTotal - c.ValorPago) ?? 0;

    protected override async Task OnInitializedAsync()
    {
        await CarregarDados();
    }

    private async Task CarregarDados()
        => _contas = await ContasPagarService.ListarTudo(_filtro);

    private async Task OnFiltroAlterado()
        => await CarregarDados();

    private async Task AbrirBaixa(Models.Financeiro.ContasPagar conta)
    {
        _erro = string.Empty;
        await _modalBaixa.Abrir(conta.Id);
    }

    private void PedirConfirmacaoEstorno(Models.Financeiro.ContasPagar conta)
    {
        _erro = string.Empty;
        _contaEstorno = conta;
        _modalConfirmacao.Abrir(
            $"Deseja estornar o pagamento da parcela {conta.NumeroParcela}/{conta.TotalParcelas} " +
            $"da NF-e {conta.NotaNumero}? A conta voltará a ficar pendente.");
    }

    private async Task ConfirmarEstorno()
    {
        if (_contaEstorno is null) return;
        try
        {
            await ContasPagarService.EstornarBaixa(_contaEstorno.Id);
            await CarregarDados();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
        _contaEstorno = null;
    }

    private static bool Vencida(Models.Financeiro.ContasPagar c)
        => c.Status is "PENDENTE" or "PARCIAL" && c.DataVencimento.Date < DateTime.Today;

    private static string BadgeStatus(string s) => s switch
    {
        "PENDENTE" => "bg-warning text-dark",
        "PARCIAL" => "bg-info text-dark",
        "PAGO" => "bg-success",
        "CANCELADO" => "bg-danger",
        _ => "bg-secondary"
    };

    private static string FormatarStatus(string s) => s switch
    {
        "PENDENTE" => "Pendente",
        "PARCIAL" => "Parcial",
        "PAGO" => "Pago",
        "CANCELADO" => "Cancelado",
        _ => s
    };
}
