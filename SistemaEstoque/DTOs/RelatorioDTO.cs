namespace SistemaEstoque.DTOs
{
    public class ValorTotalEstoqueDTO
    {
        public decimal ValorTotal { get; set; }
        public int TotalProdutos { get; set; }
        public int TotalItensEstoque { get; set; }
        public DateTime DataCalculo { get; set; }
    }

    public class ProdutoVencendoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CodigoSKU { get; set; } = string.Empty;
        public string Lote { get; set; } = string.Empty;
        public DateTime DataValidade { get; set; }
        public int DiasParaVencer { get; set; }
        public int QuantidadeEstoque { get; set; }
    }

    public class AlertaEstoqueDTO
    {
        public int TotalProdutosAbaixoMinimo { get; set; }
        public int TotalProdutosVencendo { get; set; }
        public List<ProdutoResponseDTO> ProdutosAbaixoMinimo { get; set; } = new();
        public List<ProdutoVencendoDTO> ProdutosVencendo { get; set; } = new();
    }
}