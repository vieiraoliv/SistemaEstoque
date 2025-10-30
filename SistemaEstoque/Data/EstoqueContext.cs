using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Models;

namespace SistemaEstoque.Data
{
    public class EstoqueContext : DbContext
    {
        public EstoqueContext(DbContextOptions<EstoqueContext> options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da tabela Produtos
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("PRODUTOS");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CodigoSKU)
                    .HasColumnName("CODIGOSKU")
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(e => e.CodigoSKU)
                    .IsUnique()
                    .HasDatabaseName("IDX_PRODUTOS_SKU");

                entity.Property(e => e.Nome)
                    .HasColumnName("NOME")
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Categoria)
                    .HasColumnName("CATEGORIA")
                    .IsRequired()
                    .HasConversion<int>();

                entity.Property(e => e.PrecoUnitario)
                    .HasColumnName("PRECOUNITARIO")
                    .HasColumnType("NUMBER(10,2)")
                    .IsRequired();

                entity.Property(e => e.QuantidadeMinimaEstoque)
                    .HasColumnName("QUANTIDADEMINIMAESTOQUE")
                    .IsRequired();

                entity.Property(e => e.SaldoEstoque)
                    .HasColumnName("SALDOESTOQUE")
                    .HasDefaultValue(0);

                entity.Property(e => e.DataCriacao)
                    .HasColumnName("DATACRIACAO")
                    .IsRequired();
            });

            // Configuração da tabela MovimentacoesEstoque
            modelBuilder.Entity<MovimentacaoEstoque>(entity =>
            {
                entity.ToTable("MOVIMENTACOESESTOQUE");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Tipo)
                    .HasColumnName("TIPO")
                    .IsRequired()
                    .HasConversion<int>();

                entity.Property(e => e.Quantidade)
                    .HasColumnName("QUANTIDADE")
                    .IsRequired();

                entity.Property(e => e.DataMovimentacao)
                    .HasColumnName("DATAMOVIMENTACAO")
                    .IsRequired();

                entity.Property(e => e.Lote)
                    .HasColumnName("LOTE")
                    .HasMaxLength(50);

                entity.Property(e => e.DataValidade)
                    .HasColumnName("DATAVALIDADE");

                entity.Property(e => e.ProdutoId)
                    .HasColumnName("PRODUTOID")
                    .IsRequired();

                entity.HasOne(e => e.Produto)
                    .WithMany(p => p.Movimentacoes)
                    .HasForeignKey(e => e.ProdutoId)
                    .HasConstraintName("FK_MOVIMENTACAO_PRODUTO")
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}