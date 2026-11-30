using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.Localizacao;
using SI_Bianca_Franca_2026.Models.Localizacao;
using SI_Bianca_Franca_2026.Services.Localizacao;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Localizacao;

public partial class CidadesModal
{
    [Inject] private EstadosService EstadosService { get; set; } = default!;
    [Inject] private CidadesService CidadesService { get; set; } = default!;

    [Parameter] public EventCallback<Cidades> AoSalvarComSucesso { get; set; }
    [Parameter] public EventCallback AoExcluirComSucesso { get; set; }

    private bool _aberto = false;
    private bool _confirmandoExclusao = false;
    private string _erro = string.Empty;
    private CidadesDTO _dto = new();
    private string _nomeEstado = string.Empty;
    private ModalPesquisa<Estados> _pesqEstado = default!;
    private EstadosModal _modalEstado = default!;
    private ModalConfirmacao _modalConfirmacao = default!;

    public async Task Abrir(CidadesDTO? dto = null, int idEstadoPreSelecionado = 0)
    {
        _erro = string.Empty;
        _confirmandoExclusao = false;
        _dto = dto ?? new CidadesDTO
        {
            Ativo = true,
            IdEstado = idEstadoPreSelecionado
        };

        await CarregarEstadoSelecionadoAsync();
        _aberto = true;
        StateHasChanged();
    }

    private void Fechar()
    {
        _aberto = false;
        _confirmandoExclusao = false;
        StateHasChanged();
    }

    private async Task AbrirModalEstado() => await _modalEstado.Abrir();

    // Após cadastrar um novo estado, atualiza a lista da pesquisa que está aberta
    private async Task OnEstadoSalvo(Estados _) => await _pesqEstado.Recarregar();

    // ── Estado (lupa) ─────────────────────────────────────

    private Task<List<Estados>> BuscarEstados(string? busca)
        => EstadosService.ListarTudo(new FiltroBaseDto { Busca = busca, StatusFiltro = "ativo" });

    private void SelecionarEstado(Estados estado)
    {
        _dto.IdEstado = estado.Id;
        _nomeEstado = $"{estado.Estado} ({estado.Uf})";
        StateHasChanged();
    }

    private async Task CarregarEstadoSelecionadoAsync()
    {
        var estado = _dto.IdEstado > 0 ? await EstadosService.Pesquisar(_dto.IdEstado) : null;
        _nomeEstado = estado is null ? string.Empty : $"{estado.Estado} ({estado.Uf})";
    }

    private async Task AbrirPesquisaEstado() => await _pesqEstado.Abrir();

    private async Task Salvar()
    {
        try
        {
            _erro = string.Empty;
            var cidade = new Cidades
            {
                Id = _dto.Id,
                Cidade = _dto.Cidade,
                IdEstado = _dto.IdEstado,
                CodigoIbge = _dto.CodigoIbge,
                Ddd = _dto.Ddd,
                Ativo = _dto.Ativo
            };

            if (cidade.Id == 0)
                await CidadesService.Inserir(cidade);
            else
                await CidadesService.Atualizar(cidade);

            await AoSalvarComSucesso.InvokeAsync(cidade);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }

    private void PedirConfirmacaoExclusao()
    {
        _modalConfirmacao.Abrir("Deseja realmente excluir a cidade \"" + _dto.Cidade + "\"?");
    }

    private async Task ConfirmarExclusao()
    {
        try
        {
            _erro = string.Empty;
            await CidadesService.Remover(_dto.Id);
            await AoExcluirComSucesso.InvokeAsync(_dto.Id);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }
}