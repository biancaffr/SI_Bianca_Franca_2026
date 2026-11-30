using SI_Bianca_Franca_2026.Models.Financeiro;
namespace SI_Bianca_Franca_2026.Models.Pessoa
{
    public class Fornecedores : Pessoas
    {
        public int IdCondicaoPagamento { get; set; }

        public CondicoesPagamentos? OCondicaoPagamento { get; set; }
    }
}
