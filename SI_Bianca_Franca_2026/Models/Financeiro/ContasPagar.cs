using SI_Bianca_Franca_2026.Models.Base;

namespace SI_Bianca_Franca_2026.Models.Financeiro
{
    public class ContasPagar : Pai
    {
        public string? NotaNumero { get; set; }
        public string? NotaModelo { get; set; }
        public string? NotaSerie { get; set; }
        public int IdFornecedor { get; set; }
        public int? IdCondicaoPagamento { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int NumeroParcela { get; set; } = 1;
        public int TotalParcelas { get; set; } = 1;
        public DateTime? DataEmissao { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorPago { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal ValorJuros { get; set; }
        public decimal ValorMulta { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; } = "PENDENTE";
        public string? Observacao { get; set; }

        // Somente leitura (JOIN): nomes para exibir na listagem
        public string NomeFornecedor { get; set; } = string.Empty;
        public string? NomeCondicaoPagamento { get; set; }

        // Somente leitura (JOIN): percentuais da condição, usados para sugerir encargos na baixa
        public decimal DescontoPercentual { get; set; }
        public decimal MultaPercentual { get; set; }
        public decimal JurosPercentual { get; set; }
    }
}
