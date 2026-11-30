using SI_Bianca_Franca_2026.Models.Base;

namespace SI_Bianca_Franca_2026.Models.Produto
{
    public class Produtos : Pai
    {
        public string Produto { get; set; } = string.Empty;
        public string? Referencia { get; set; }
        public decimal? PrecoVenda { get; set; }
        public decimal EstoqueMinimo { get; set; }
        public decimal PesoBruto { get; set; }
        public decimal PesoLiquido { get; set; }
        // Saldo e custo médio: só leitura na tela; atualizados pelas NF-e de entrada
        public decimal Saldo { get; set; }
        public decimal CustoMedio { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public int IdUnidadeMedida { get; set; }
        public string? Observacao { get; set; }
        public Categorias? OCategoria { get; set; }
        public UnidadesMedida? OUnidadeMedida { get; set; }
    }
}