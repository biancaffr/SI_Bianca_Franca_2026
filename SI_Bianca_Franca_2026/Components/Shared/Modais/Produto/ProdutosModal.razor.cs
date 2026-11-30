using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.Produto;
using SI_Bianca_Franca_2026.Models.Produto;
using SI_Bianca_Franca_2026.Services.Produto;
using System.Globalization;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Produto;

public partial class ProdutosModal
{
    [Inject] private ProdutosService ProdutosService { get; set; } = default!;
    [Inject] private CategoriasService CategoriasService { get; set; } = default!;
    [Inject] private UnidadesMedidaService UnidadesMedidaService { get; set; } = default!;

    [Parameter] public EventCallback<Produtos> AoSalvarComSucesso { get; set; }
    [Parameter] public EventCallback<int> AoExcluirComSucesso { get; set; }

    private bool _aberto = false;
    private bool _carregando = false;
    private string _erro = string.Empty;


    private ProdutosDTO _dto = new();

    private CategoriasModal _modalCategoria = default!;
    private UnidadesMedidaModal _modalUnidade = default!;
    private ModalConfirmacao _modalConfirmacao = default!;
    private ModalPesquisa<Categorias> _pesqCategoria = default!;
    private ModalPesquisa<UnidadesMedida> _pesqUnidade = default!;

    private static readonly CultureInfo _ptBR = CultureInfo.GetCultureInfo("pt-BR");

    private string EstoqueMinimoTexto
    {
        get => _dto.EstoqueMinimo == 0 ? string.Empty : _dto.EstoqueMinimo.ToString("0.####", _ptBR);
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                _dto.EstoqueMinimo = 0;
            else if (decimal.TryParse(value, NumberStyles.Any, _ptBR, out var r))
                _dto.EstoqueMinimo = r;
        }
    }

    private string PrecoVendaTexto
    {
        get => _dto.PrecoVenda?.ToString("N2", _ptBR) ?? "";
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                _dto.PrecoVenda = null;
            else if (decimal.TryParse(value, NumberStyles.Any, _ptBR, out var r))
                _dto.PrecoVenda = r;
        }
    }

    private string PesoBrutoTexto
    {
        get => _dto.PesoBruto == 0 ? string.Empty : _dto.PesoBruto.ToString("0.####", _ptBR);
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                _dto.PesoBruto = 0;
            else if (decimal.TryParse(value, NumberStyles.Any, _ptBR, out var r))
                _dto.PesoBruto = r;
        }
    }

    private string PesoLiquidoTexto
    {
        get => _dto.PesoLiquido == 0 ? string.Empty : _dto.PesoLiquido.ToString("0.####", _ptBR);
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                _dto.PesoLiquido = 0;
            else if (decimal.TryParse(value, NumberStyles.Any, _ptBR, out var r))
                _dto.PesoLiquido = r;
        }
    }

    public async Task AbrirNovo()
    {
        _erro = string.Empty;
        _dto = new ProdutosDTO { Ativo = true };
        _aberto = true;
        StateHasChanged();
        await Task.CompletedTask;
    }

    public async Task AbrirEditar(int id)
    {
        _erro = string.Empty;
        _carregando = true;
        _aberto = true;
        StateHasChanged();

        var produto = await ProdutosService.Pesquisar(id);
        if (produto is null)
        {
            _aberto = false;
            StateHasChanged();
            return;
        }

        _dto = new ProdutosDTO
        {
            Id = produto.Id,
            Produto = produto.Produto,
            Referencia = produto.Referencia,
            PrecoVenda = produto.PrecoVenda,
            EstoqueMinimo = produto.EstoqueMinimo,
            PesoBruto = produto.PesoBruto,
            PesoLiquido = produto.PesoLiquido,
            Saldo = produto.Saldo,
            Tipo = produto.Tipo,
            IdCategoria = produto.IdCategoria,
            NomeCategoria = produto.OCategoria?.Categoria,
            IdUnidadeMedida = produto.IdUnidadeMedida,
            NomeUnidadeMedida = produto.OUnidadeMedida is null
                ? null
                : $"{produto.OUnidadeMedida.Sigla} — {produto.OUnidadeMedida.UnidadeMedida}",
            Observacao = produto.Observacao,
            Ativo = produto.Ativo,
            DataCriacao = produto.DataCriacao,
            DataUltimaAlteracao = produto.DataUltimaAlteracao,
            NomeUsuarioAlteracao = produto.NomeUsuarioAlteracao
        };

        _carregando = false;
        StateHasChanged();
    }

    private void Fechar()
    {
        _aberto = false;
        StateHasChanged();
    }

    private async Task Salvar()
    {
        try
        {
            _erro = string.Empty;

            if (_dto.PrecoVenda > 99999.99m)
            {
                _erro = "Preço de Venda: valor máximo permitido é 99.999,99.";
                return;
            }
            if (_dto.EstoqueMinimo > 999999.9999m)
            {
                _erro = "Estoque Mínimo: valor máximo permitido é 999.999,9999.";
                return;
            }
            if (_dto.PesoBruto > 999999999.9999m || _dto.PesoLiquido > 999999999.9999m)
            {
                _erro = "Peso: valor máximo permitido é 999.999.999,9999.";
                return;
            }
            if (_dto.PesoLiquido > _dto.PesoBruto && _dto.PesoBruto > 0)
            {
                _erro = "O peso líquido não pode ser maior que o peso bruto.";
                return;
            }

            var produto = new Produtos
            {
                Id = _dto.Id,
                Produto = _dto.Produto,
                Referencia = _dto.Referencia,
                PrecoVenda = _dto.PrecoVenda,
                EstoqueMinimo = _dto.EstoqueMinimo,
                PesoBruto = _dto.PesoBruto,
                PesoLiquido = _dto.PesoLiquido,
                Tipo = _dto.Tipo,
                IdCategoria = _dto.IdCategoria,
                IdUnidadeMedida = _dto.IdUnidadeMedida,
                Observacao = _dto.Observacao,
                Ativo = _dto.Ativo,
                DataCriacao = _dto.DataCriacao
            };

            if (produto.Id == 0)
            {
                var id = await ProdutosService.Inserir(produto);
                produto.Id = id;
            }
            else
            {
                await ProdutosService.Atualizar(produto);
            }

            await AoSalvarComSucesso.InvokeAsync(produto);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }

    // ── Categoria (lupa) ──────────────────────────────────

    private Task<List<Categorias>> BuscarCategorias(string? busca)
        => CategoriasService.ListarTudo(new FiltroBaseDto { Busca = busca, StatusFiltro = "ativo" });

    private void SelecionarCategoria(Categorias categoria)
    {
        _dto.IdCategoria = categoria.Id;
        _dto.NomeCategoria = categoria.Categoria;
        StateHasChanged();
    }

    private async Task AbrirPesquisaCategoria() => await _pesqCategoria.Abrir();
    private void AbrirModalNovaCategoria() => _modalCategoria.Abrir();

    // Após cadastrar uma nova categoria, atualiza a lista da pesquisa que está aberta
    private async Task OnCategoriaSalva(Categorias _) => await _pesqCategoria.Recarregar();

    // ── Unidade de medida (lupa) ──────────────────────────

    private Task<List<UnidadesMedida>> BuscarUnidades(string? busca)
        => UnidadesMedidaService.ListarTudo(new FiltroBaseDto { Busca = busca, StatusFiltro = "ativo" });

    private void SelecionarUnidade(UnidadesMedida unidade)
    {
        _dto.IdUnidadeMedida = unidade.Id;
        _dto.NomeUnidadeMedida = $"{unidade.Sigla} — {unidade.UnidadeMedida}";
        StateHasChanged();
    }

    private async Task AbrirPesquisaUnidade() => await _pesqUnidade.Abrir();
    private void AbrirModalNovaUnidade() => _modalUnidade.Abrir();

    // Após cadastrar uma nova unidade, atualiza a lista da pesquisa que está aberta
    private async Task OnUnidadeSalva(UnidadesMedida _) => await _pesqUnidade.Recarregar();

    // ── Exclusão ──────────────────────────────────────────

    private void PedirConfirmacaoExclusao()
    {
        _modalConfirmacao.Abrir($"Deseja realmente excluir o produto \"{_dto.Produto}\"?");
    }

    private async Task ConfirmarExclusao()
    {
        try
        {
            _erro = string.Empty;
            await ProdutosService.Remover(_dto.Id);
            await AoExcluirComSucesso.InvokeAsync(_dto.Id);
            Fechar();
        }
        catch (Exception ex)
        {
            _erro = ex.Message;
        }
    }
}
