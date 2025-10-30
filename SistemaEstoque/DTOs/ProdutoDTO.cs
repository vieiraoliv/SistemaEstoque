using SistemaEstoque.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SistemaEstoque.DTOs
{
    public class ProdutoDTO
    {
        [Required(ErrorMessage = "Código SKU é obrigatório")]
        [StringLength(50, ErrorMessage = "Código SKU deve ter no máximo 50 caracteres")]
        public string CodigoSKU { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(200, ErrorMessage = "Nome deve ter no máximo 200 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Categoria é obrigatória")]
        public CategoriaProduto Categoria { get; set; }

        [Required(ErrorMessage = "Preço unitário é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Preço unitário deve ser maior que zero")]
        public decimal PrecoUnitario { get; set; }

        [Required(ErrorMessage = "Quantidade mínima em estoque é obrigatória")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantidade mínima não pode ser negativa")]
        public int QuantidadeMinimaEstoque { get; set; }
    }

    public class ProdutoResponseDTO
    {
        public int Id { get; set; }
        public string CodigoSKU { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecoUnitario { get; set; }
        public int QuantidadeMinimaEstoque { get; set; }
        public int SaldoEstoque { get; set; }
        public DateTime DataCriacao { get; set; }
        public bool AbaixoEstoqueMinimo { get; set; }
        public decimal ValorTotalEstoque { get; set; }
    }
}