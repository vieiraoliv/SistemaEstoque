using SistemaEstoque.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SistemaEstoque.DTOs
{
    public class MovimentacaoDTO
    {
        [Required(ErrorMessage = "ID do produto é obrigatório")]
        public int ProdutoId { get; set; }

        [Required(ErrorMessage = "Tipo de movimentação é obrigatório")]
        public TipoMovimentacao Tipo { get; set; }

        [Required(ErrorMessage = "Quantidade é obrigatória")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
        public int Quantidade { get; set; }

        [StringLength(50, ErrorMessage = "Lote deve ter no máximo 50 caracteres")]
        public string? Lote { get; set; }

        public DateTime? DataValidade { get; set; }
    }

    public class MovimentacaoResponseDTO
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public string? Lote { get; set; }
        public DateTime? DataValidade { get; set; }
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public string ProdutoSKU { get; set; } = string.Empty;
    }
}