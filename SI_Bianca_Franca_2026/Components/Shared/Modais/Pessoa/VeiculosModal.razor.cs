using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.Components.Shared.Modais.Localizacao;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.Pessoa;
using SI_Bianca_Franca_2026.Models.Localizacao;
using SI_Bianca_Franca_2026.Models.Pessoa;
using SI_Bianca_Franca_2026.Services.Localizacao;
using SI_Bianca_Franca_2026.Services.Pessoa;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Pessoa;

public partial class VeiculosModal
{
    [Inject] private VeiculosService VeiculosService { get; set; } = default!;
    [Inject] private EstadosService EstadosService { get; set; } = default!;
    [Inject] private TransportadorasService TransportadorasService { get; set; } = default!;

    [Parameter] public EventCallback<Veiculos> AoSalvarComSucesso { get; set; }
    [Parameter] public EventCallback<int> AoExcluirComSucesso { get; set; }

    private bool _aberto = false;
    private bool _carregando = false;
    private string _erro = string.Empty;
    private VeiculosDTO _dto = new();
    private string _nomeEstado = string.Empty;
    private string _nomeTransportadora = string.Empty;
    private ModalPesquisa<Estados> _pesqEstado = default!;
    private ModalPesquisa<Transportadoras> _pesqTransportadora = default!;
    private TransportadorasModal _modalTransportadora = default!;
    private EstadosModal _modalEstado = default!;
    private ModalConfirmacao _modalConfirmacao = default!;

    public async Task Abrir(VeiculosDTO? dto = null)
    {
        _erro = string.Empty;
        _carregando = true;
        _aberto = true;
        StateHasChanged();

        _dto = dto ?? new VeiculosDTO { Ativo = true };

        await CarregarEstadoSelecionadoAsync();
        await CarregarTransportadoraSelecionadaAsync();

        _carregando = false;
        StateHasChanged();
    }

    private void Fechar()
    {
        _aberto = false;
        StateHasChanged();
    }

    private async Task AbrirModalNovoEstado() => await _modalEstado.Abrir();

    // Após cadastrar um novo estado, atualiza a lista da pesquisa que está aberta
    private async Task OnEstadoSalvoAsync(Estados _) => await _pesqEstado.Recarregar();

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

    // ── Transportadora (lupa) ─────────────────────────────

    private Task<List<Transportadoras>> BuscarTransportadoras(string? busca)
        => TransportadorasService.ListarTudo(new FiltroBaseDto { Busca = busca, StatusFiltro = "ativo" });

    private void SelecionarTransportadora(Transportadoras t)
    {
        _dto.IdTransportadora = t.Id;
        _nomeTransportadora = t.NomeRazaoSocial;
        StateHasChanged();
    }

    private void LimparTransportadora()
    {
        _dto.IdTransportadora = null;
        _nomeTransportadora = string.Empty;
        StateHasChanged();
    }

    private async Task CarregarTransportadoraSelecionadaAsync()
    {
        var t = _dto.IdTransportadora > 0 ? await TransportadorasService.Pesquisar(_dto.IdTransportadora.Value) : null;
        _nomeTransportadora = t?.NomeRazaoSocial ?? string.Empty;
    }

    private async Task AbrirPesquisaTransportadora() => await _pesqTransportadora.Abrir();
    private async Task AbrirModalTransportadora() => await _modalTransportadora.AbrirNovo();

    // Após cadastrar uma nova transportadora, atualiza a lista da pesquisa que está aberta
    private async Task OnTransportadoraSalva(Transportadoras _) => await _pesqTransportadora.Recarregar();

    private async Task Salvar()
    {
        try
        {
            _erro = string.Empty;

            var veiculo = new Veiculos
            {
                Id = _dto.Id,
                IdTransportadora = _dto.IdTransportadora,
                IdEstado = _dto.IdEstado,
                Placa = _dto.Placa,
                Rntrc = _dto.Rntrc,
                Renavam = _dto.Renavam,
                TipoVeiculo = _dto.TipoVeiculo,
                MarcaModelo = _dto.MarcaModelo,
                Observacao = _dto.Observacao,
                Ativo = _dto.Ativo,
                DataCriacao = _dto.DataCriacao
            };

            if (veiculo.Id == 0)
                await VeiculosService.Inserir(veiculo);
            else
                await VeiculosService.Atualizar(veiculo);

            await AoSalvarComSucesso.InvokeAsync(veiculo);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }

    private void PedirConfirmacaoExclusao()
    {
        _modalConfirmacao.Abrir($"Deseja realmente excluir o veículo com placa \"{_dto.Placa}\"?");
    }

    private async Task ConfirmarExclusao()
    {
        try
        {
            _erro = string.Empty;
            await VeiculosService.Remover(_dto.Id);
            await AoExcluirComSucesso.InvokeAsync(_dto.Id);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }
}