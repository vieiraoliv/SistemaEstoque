using SistemaEstoque.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEstoque.Models
{
    [Table("PRODUTOS")]
    public class Produto
    {
        [Key]
        [Column("ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("CODIGOSKU")]
        [StringLength(50)]
        public string CodigoSKU { get; set; } = string.Empty;

        [Required]
        [Column("NOME")]
        [StringLength(200)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Column("CATEGORIA")]
        public CategoriaProduto Categoria { get; set; }

        [Required]
        [Column("PRECOUNITARIO", TypeName = "NUMBER(10,2)")]
        public decimal PrecoUnitario { get; set; }

        [Required]
        [Column("QUANTIDADEMINIMAESTOQUE")]
        public int QuantidadeMinimaEstoque { get; set; }

        [Required]
        [Column("DATACRIACAO")]
        public DateTime DataCriacao { get; set; } = DateTime.Now;

        [Column("SALDOESTOQUE")]
        public int SaldoEstoque { get; set; } = 0;

        // Relacionamento com Movimentações
        public virtual ICollection<MovimentacaoEstoque> Movimentacoes { get; set; } = new List<MovimentacaoEstoque>();
    }
}