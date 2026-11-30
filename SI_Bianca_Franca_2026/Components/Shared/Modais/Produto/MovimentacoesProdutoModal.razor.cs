using Microsoft.AspNetCore.Components;
using SI_Bianca_Franca_2026.DTOs.Produto;
using SI_Bianca_Franca_2026.Models.Produto;
using SI_Bianca_Franca_2026.Services.Produto;
using System.Globalization;

namespace SI_Bianca_Franca_2026.Components.Shared.Modais.Produto;

/// <summary>Modal somente de visualização das movimentações de estoque de um produto.</summary>
public partial class MovimentacoesProdutoModal
{
    [Inject] private ProdutosService ProdutosService { get; set; } = default!;

    private bool _aberto = false;
    private bool _carregando = false;
    private Produtos? _produto;
    private List<MovimentacaoProdutoDTO> _movimentacoes = new();

    private static readonly CultureInfo _ptBR = CultureInfo.GetCultureInfo("pt-BR");

    public async Task Abrir(Produtos produto)
    {
        _produto = produto;
        _carregando = true;
        _aberto = true;
        StateHasChanged();

        _movimentacoes = await ProdutosService.ListarMovimentacoes(produto.Id);

        _carregando = false;
        StateHasChanged();
    }

    private void Fechar()
    {
        _aberto = false;
        StateHasChanged();
    }
}
