using SistemaEstoque.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEstoque.Models
{
    [Table("MOVIMENTACOESESTOQUE")]
    public class MovimentacaoEstoque
    {
        [Key]
        [Column("ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("TIPO")]
        public TipoMovimentacao Tipo { get; set; }

        [Required]
        [Column("QUANTIDADE")]
        public int Quantidade { get; set; }

        [Required]
        [Column("DATAMOVIMENTACAO")]
        public DateTime DataMovimentacao { get; set; } = DateTime.Now;

        // Campos específicos para produtos perecíveis
        [Column("LOTE")]
        [StringLength(50)]
        public string? Lote { get; set; }

        [Column("DATAVALIDADE")]
        public DateTime? DataValidade { get; set; }

        // Relacionamento com Produto
        [Required]
        [Column("PRODUTOID")]
        public int ProdutoId { get; set; }

        [ForeignKey("ProdutoId")]
        public virtual Produto Produto { get; set; } = null!;
    }
}