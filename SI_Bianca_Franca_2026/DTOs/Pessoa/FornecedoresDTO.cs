using System.ComponentModel.DataAnnotations;

namespace SI_Bianca_Franca_2026.DTOs.Pessoa
{
    public class FornecedoresDTO : PessoasDTO
    {
        [Required(ErrorMessage = "Campo obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma Condição de Pagamento válida")]
        public int IdCondicaoPagamento { get; set; }
        public string? NomeCondicaoPagamento { get; set; }
    }
}
