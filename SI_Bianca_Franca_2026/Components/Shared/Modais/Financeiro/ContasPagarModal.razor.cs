using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.Models.Financeiro;
using SI_Bianca_Franca_2026.Services.Financeiro;
using System.Globalization;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Financeiro;

/// <summary>Modal de baixa (pagamento) de uma conta a pagar.</summary>
public partial class ContasPagarModal
{
    [Inject] private ContasPagarService ContasPagarService { get; set; } = default!;

    [Parameter] public EventCallback AoBaixarComSucesso { get; set; }

    private bool _aberto = false;
    private string _erro = string.Empty;
    private ContasPagar? _conta;

    private DateTime _dataPagamento = DateTime.Today;
    private decimal _desconto;
    private decimal _juros;
    private decimal _multa;
    private decimal _valorPago;
    private string? _observacao;

    private static readonly CultureInfo _ptBR = CultureInfo.GetCultureInfo("pt-BR");

    // O que ainda falta pagar, já com desconto/juros/multa
    private decimal RestanteAPagar => _conta is null
        ? 0
        : _conta.ValorOriginal - _desconto + _juros + _multa - _conta.ValorPago;

    public async Task Abrir(int id)
    {
        _erro = string.Empty;
        _conta = await ContasPagarService.Pesquisar(id);
        if (_conta is null) return;

        _dataPagamento = DateTime.Today;
        _observacao = _conta.Observacao;

        if (_conta.Status == "PARCIAL")
        {
            // Segunda baixa: mantém os encargos já lançados
            _desconto = _conta.ValorDesconto;
            _juros = _conta.ValorJuros;
            _multa = _conta.ValorMulta;
        }
        else
        {
            SugerirEncargos();
        }
        _valorPago = RestanteAPagar;

        _aberto = true;
        StateHasChanged();
    }

    private void SugerirEncargos()
    {
        if (_conta is null) return;
        (_desconto, _juros, _multa) = ContasPagarService.CalcularEncargos(_conta, _dataPagamento);
    }

    private void OnDataPagamentoAlterada(ChangeEventArgs e)
    {
        if (!DateTime.TryParse(e.Value?.ToString(), out var data)) return;
        _dataPagamento = data;
        SugerirEncargos();
        _valorPago = RestanteAPagar;
    }

    private void AtualizarValor(ChangeEventArgs e, Action<decimal> setter)
    {
        var texto = e.Value?.ToString();
        if (string.IsNullOrWhiteSpace(texto)) { setter(0); return; }
        if (decimal.TryParse(texto.Replace("R$", "").Trim(), NumberStyles.Any, _ptBR, out var r) && r >= 0)
            setter(Math.Round(r, 2, MidpointRounding.AwayFromZero));
    }

    private async Task Confirmar()
    {
        try
        {
            _erro = string.Empty;
            await ContasPagarService.Baixar(_conta!.Id, _dataPagamento, _valorPago,
                _desconto, _juros, _multa, _observacao);
            await AoBaixarComSucesso.InvokeAsync();
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }

    private void Fechar()
    {
        _aberto = false;
        StateHasChanged();
    }
}
