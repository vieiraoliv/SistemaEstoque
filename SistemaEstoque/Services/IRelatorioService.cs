using SistemaEstoque.DTOs;

namespace SistemaEstoque.Services
{
    public interface IRelatorioService
    {
        Task<ValorTotalEstoqueDTO> CalcularValorTotalEstoque();
        Task<List<ProdutoVencendoDTO>> ListarProdutosVencendoEm7Dias();
        Task<List<ProdutoResponseDTO>> ListarProdutosAbaixoEstoqueMinimo();
        Task<AlertaEstoqueDTO> ObterAlertasGerais();
    }
}