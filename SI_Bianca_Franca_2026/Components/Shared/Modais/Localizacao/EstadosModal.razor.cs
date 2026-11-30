using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.Localizacao;
using SI_Bianca_Franca_2026.Models.Localizacao;
using SI_Bianca_Franca_2026.Services.Localizacao;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Localizacao;

public partial class EstadosModal
{
    [Inject] private PaisesService PaisesService { get; set; } = default!;
    [Inject] private EstadosService EstadosService { get; set; } = default!;

    [Parameter] public EventCallback<Estados> AoSalvarComSucesso { get; set; }
    [Parameter] public EventCallback<int> AoExcluirComSucesso { get; set; }


    private bool _aberto = false;
    private string _erro = string.Empty;
    private EstadosDTO _dto = new();
    private string _nomePais = string.Empty;
    private ModalPesquisa<Paises> _pesqPais = default!;
    private PaisesModal _modalPais = default!;
    private ModalConfirmacao _modalConfirmacao = default!;

    public async Task Abrir(EstadosDTO? dto = null, int idPaisPreSelecionado = 0)
    {
        _erro = string.Empty;
        _dto = dto ?? new EstadosDTO
        {
            Ativo = true,
            IdPais = idPaisPreSelecionado
        };

        await CarregarPaisSelecionadoAsync();
        _aberto = true;
        StateHasChanged();
    }

    private void Fechar()
    {
        _aberto = false;
        StateHasChanged();
    }

    // Após cadastrar um novo país, atualiza a lista da pesquisa que está aberta
    private async Task OnPaisSalvo(Paises _) => await _pesqPais.Recarregar();

    // ── País (lupa) ───────────────────────────────────────

    private Task<List<Paises>> BuscarPaises(string? busca)
        => PaisesService.ListarTudo(new FiltroBaseDto { Busca = busca, StatusFiltro = "ativo" });

    private void SelecionarPais(Paises pais)
    {
        _dto.IdPais = pais.Id;
        _nomePais = pais.Pais;
        StateHasChanged();
    }

    private async Task CarregarPaisSelecionadoAsync()
    {
        var pais = _dto.IdPais > 0 ? await PaisesService.Pesquisar(_dto.IdPais) : null;
        _nomePais = pais?.Pais ?? string.Empty;
    }

    private async Task AbrirPesquisaPais() => await _pesqPais.Abrir();
    private void AbrirModalPais() => _modalPais.Abrir();

    private async Task Salvar()
    {
        try
        {
            _erro = string.Empty;
            var estado = new Estados
            {
                Id = _dto.Id,
                Estado = _dto.Estado,
                Uf = _dto.Uf,
                IdPais = _dto.IdPais,
                Ativo = _dto.Ativo
            };

            if (estado.Id == 0)
                await EstadosService.Inserir(estado);
            else
                await EstadosService.Atualizar(estado);

            await AoSalvarComSucesso.InvokeAsync(estado);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }

    private void PedirConfirmacaoExclusao()
    {
        _modalConfirmacao.Abrir($"Deseja realmente excluir o estado \"{_dto.Estado}\"?");
    }

    private async Task ConfirmarExclusao()
    {
        try
        {
            _erro = string.Empty;
            await EstadosService.Remover(_dto.Id);
            await AoExcluirComSucesso.InvokeAsync(_dto.Id);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }
}