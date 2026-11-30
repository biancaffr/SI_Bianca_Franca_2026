using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.Pessoa;
using SI_Bianca_Franca_2026.Models.Localizacao;
using SI_Bianca_Franca_2026.Services.Localizacao;
using SI_Bianca_Franca_2026.Components.Shared.Modais.Localizacao;
using Microsoft.AspNetCore.Components;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Pessoa
{
    public abstract class PessoaModalBase<TDto> : ComponentBase
        where TDto : PessoasDTO, new()
    {
        [Inject] protected CidadesService CidadesService { get; set; } = default!;

        protected TDto _dto = new();
        protected Cidades? _cidadeSelecionada;
        protected CidadesModal _modalCidade = default!;
        protected ModalPesquisa<Cidades> _pesqCidade = default!;

        protected bool EhBrasileiro =>
            _cidadeSelecionada?.OEstado?.OPais?.Sigla == "BRA";

        protected string NomeCidadeSelecionada =>
            _cidadeSelecionada is null ? string.Empty : FormatarCidade(_cidadeSelecionada);

        // Carrega a cidade já gravada no registro (para exibir no campo da lupa)
        protected async Task CarregarCidadeSelecionadaAsync()
        {
            _cidadeSelecionada = _dto.IdCidade > 0
                ? await CidadesService.Pesquisar(_dto.IdCidade)
                : null;
        }

        protected string FormatarCidade(Cidades cidade) =>
            $"{cidade.Cidade} - {cidade.OEstado?.Uf}";

        // Lupa: pesquisa e seleção de cidade
        protected Task<List<Cidades>> BuscarCidades(string? busca)
            => CidadesService.ListarTudo(new FiltroBaseDto { Busca = busca, StatusFiltro = "ativo" });

        protected void SelecionarCidade(Cidades cidade)
        {
            _dto.IdCidade = cidade.Id;
            _cidadeSelecionada = cidade;
            StateHasChanged();
        }

        protected async Task AbrirPesquisaCidade() => await _pesqCidade.Abrir();

        // Após cadastrar uma nova cidade, atualiza a lista da pesquisa que está aberta
        protected async Task OnCidadeSalvaAsync(Cidades _) => await _pesqCidade.Recarregar();

        protected async Task AbrirModalNovaCidade() => await _modalCidade.Abrir();
    }
}