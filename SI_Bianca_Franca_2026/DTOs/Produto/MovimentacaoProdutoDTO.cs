namespace SI_Bianca_Franca_2026.DTOs.Produto
{
    /// <summary>
    /// Uma movimentação de estoque do produto, montada a partir das NF-e de entrada:
    /// nota confirmada = ENTRADA; nota cancelada = ENTRADA + ESTORNO.
    /// </summary>
    public class MovimentacaoProdutoDTO
    {
        public DateTime Data { get; set; }
        public string Tipo { get; set; } = string.Empty;   // ENTRADA | ESTORNO
        public string NotaNumero { get; set; } = string.Empty;
        public string NotaModelo { get; set; } = string.Empty;
        public string NotaSerie { get; set; } = string.Empty;
        public string NomeFornecedor { get; set; } = string.Empty;
        public decimal Quantidade { get; set; }
        public decimal CustoUnitario { get; set; }

        // Calculado na tela, percorrendo as movimentações em ordem
        public decimal SaldoApos { get; set; }
    }
}
