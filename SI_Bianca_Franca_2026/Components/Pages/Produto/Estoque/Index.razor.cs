using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.Components.Shared.Modais.Produto;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using ProdutoModel = SI_Bianca_Franca_2026.Models.Produto.Produtos;
using SI_Bianca_Franca_2026.Services.Produto;
using System.Globalization;

namespace SI_Bianca_Franca_2026.Components.Pages.Produto.Estoque;

/// <summary>
/// Tela somente de visualização do estoque: saldo e custo médio gravados no produto
/// (atualizados pelas NF-e de entrada) e as movimentações de cada produto.
/// </summary>
public partial class Index
{
    [Inject] private ProdutosService ProdutosService { get; set; } = default!;

    private List<ProdutoModel>? _produtos;
    private FiltroProdutosDto _filtro = new() { StatusFiltro = "ativo" };
    private string _situacaoFiltro = "todos";
    private MovimentacoesProdutoModal _modalMovimentacoes = default!;

    private static readonly CultureInfo _ptBR = CultureInfo.GetCultureInfo("pt-BR");

    private IEnumerable<ProdutoModel> ProdutosFiltrados => (_produtos ?? new()).Where(p => _situacaoFiltro switch
    {
        "abaixo" => p.Saldo > 0 && p.Saldo < p.EstoqueMinimo,
        "zerado" => p.Saldo <= 0,
        _ => true
    });

    private decimal ValorTotalEstoque => ProdutosFiltrados.Sum(p => p.Saldo * p.CustoMedio);

    protected override async Task OnInitializedAsync()
    {
        await CarregarDados();
    }

    private async Task CarregarDados()
        => _produtos = await ProdutosService.ListarTudo(_filtro);

    private async Task OnFiltroAlterado()
        => await CarregarDados();

    private async Task AbrirMovimentacoes(ProdutoModel produto)
        => await _modalMovimentacoes.Abrir(produto);
}
