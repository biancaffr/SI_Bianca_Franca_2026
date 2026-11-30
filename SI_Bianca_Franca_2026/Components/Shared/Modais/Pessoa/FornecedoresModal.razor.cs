using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.Components.Shared.Modais.Financeiro;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.Pessoa;
using SI_Bianca_Franca_2026.Models.Financeiro;
using SI_Bianca_Franca_2026.Models.Pessoa;
using SI_Bianca_Franca_2026.Services.Financeiro;
using SI_Bianca_Franca_2026.Services.Pessoa;
using System.Globalization;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Pessoa;

public partial class FornecedoresModal : PessoaModalBase<FornecedoresDTO>
{
    [Inject] private FornecedoresService FornecedoresService { get; set; } = default!;
    [Inject] private CondicoesPagamentosService CondicoesPagamentosService { get; set; } = default!;

    [Parameter] public EventCallback<Fornecedores> AoSalvarComSucesso { get; set; }
    [Parameter] public EventCallback<int> AoExcluirComSucesso { get; set; }


    private bool _aberto = false;
    private bool _carregando = false;
    private string _erro = string.Empty;

    private ModalConfirmacao _modalConfirmacao = default!;
    private ModalPesquisa<CondicoesPagamentos> _pesqCondicao = default!;
    private CondicoesPagamentosModal _modalCondicao = default!;
    private static readonly CultureInfo _ptBR = CultureInfo.GetCultureInfo("pt-BR");


    public async Task AbrirNovo()
    {
        _erro = string.Empty;
        _dto = new FornecedoresDTO { Ativo = true };
        await CarregarCidadeSelecionadaAsync();
        _aberto = true;
        StateHasChanged();
    }

    public async Task AbrirEditar(int id)
    {
        _erro = string.Empty;
        _carregando = true;
        _aberto = true;
        StateHasChanged();

        var fornecedor = await FornecedoresService.Pesquisar(id);
        if (fornecedor is null) { _aberto = false; StateHasChanged(); return; }

        _dto = new FornecedoresDTO
        {
            Id = fornecedor.Id,
            TipoPessoa = fornecedor.TipoPessoa,
            NomeRazaoSocial = fornecedor.NomeRazaoSocial,
            CpfCnpj = fornecedor.CpfCnpj,
            RgIe = fornecedor.RgIe,
            ApelidoNomeFantasia = fornecedor.ApelidoNomeFantasia,
            IdCidade = fornecedor.IdCidade,
            Bairro = fornecedor.Bairro,
            Logradouro = fornecedor.Logradouro,
            Numero = fornecedor.Numero,
            Complemento = fornecedor.Complemento,
            Cep = fornecedor.Cep,
            Telefone = fornecedor.Telefone,
            Email = fornecedor.Email,
            Observacao = fornecedor.Observacao,
            IdCondicaoPagamento = fornecedor.IdCondicaoPagamento,
            NomeCondicaoPagamento = fornecedor.OCondicaoPagamento?.CondicaoPagamento,
            Ativo = fornecedor.Ativo,
            DataCriacao = fornecedor.DataCriacao,
            DataUltimaAlteracao = fornecedor.DataUltimaAlteracao,
            NomeUsuarioAlteracao = fornecedor.NomeUsuarioAlteracao
        };

        await CarregarCidadeSelecionadaAsync();

        _carregando = false;
        StateHasChanged();
    }

    private void Fechar() { _aberto = false; StateHasChanged(); }

    private async Task Salvar()
    {
        try
        {
            _erro = string.Empty;
            if (EhBrasileiro && string.IsNullOrWhiteSpace(_dto.CpfCnpj))
            {
                _erro = "CPF/CNPJ é obrigatório para fornecedores do Brasil.";
                return;
            }
            var fornecedor = MapearParaModel();
            if (fornecedor.Id == 0) await FornecedoresService.Inserir(fornecedor);
            else await FornecedoresService.Atualizar(fornecedor);
            await AoSalvarComSucesso.InvokeAsync(fornecedor);
            Fechar();
        }
        catch (Exception ex) { _erro = ex.Message; }
    }
    private void PedirConfirmacaoExclusao()
    {
        _modalConfirmacao.Abrir($"Deseja realmente excluir o fornecedor \"{_dto.NomeRazaoSocial}\"?");
    }

    private async Task ConfirmarExclusao()
    {
        try
        {
            _erro = string.Empty;
            await FornecedoresService.Remover(_dto.Id);
            await AoExcluirComSucesso.InvokeAsync(_dto.Id);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }

    // ── Condição de pagamento (lupa) ──────────────────────

    private Task<List<CondicoesPagamentos>> BuscarCondicoes(string? busca)
        => CondicoesPagamentosService.ListarTudo(new FiltroBaseDto { Busca = busca, StatusFiltro = "ativo" });

    private void SelecionarCondicao(CondicoesPagamentos cp)
    {
        _dto.IdCondicaoPagamento = cp.Id;
        _dto.NomeCondicaoPagamento = cp.CondicaoPagamento;
        StateHasChanged();
    }

    private async Task AbrirPesquisaCondicao() => await _pesqCondicao.Abrir();
    private async Task AbrirModalCondicao() => await _modalCondicao.AbrirNovo();

    // Após cadastrar uma nova condição, atualiza a lista da pesquisa que está aberta
    private async Task OnCondicaoSalva(CondicoesPagamentos _) => await _pesqCondicao.Recarregar();

    private Fornecedores MapearParaModel() => new()
    {
        Id = _dto.Id,
        TipoPessoa = _dto.TipoPessoa,
        NomeRazaoSocial = _dto.NomeRazaoSocial,
        CpfCnpj = _dto.CpfCnpj != null ? new string(_dto.CpfCnpj.Where(char.IsDigit).ToArray()) : null,
        RgIe = _dto.RgIe,
        ApelidoNomeFantasia = _dto.ApelidoNomeFantasia,
        IdCidade = _dto.IdCidade,
        Bairro = _dto.Bairro,
        Logradouro = _dto.Logradouro,
        Numero = _dto.Numero,
        Complemento = _dto.Complemento,
        Cep = _dto.Cep,
        Telefone = _dto.Telefone,
        Email = _dto.Email,
        Observacao = _dto.Observacao,
        IdCondicaoPagamento = _dto.IdCondicaoPagamento,
        Ativo = _dto.Ativo,
        DataCriacao = _dto.DataCriacao
    };
}