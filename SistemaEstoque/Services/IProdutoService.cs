
using SistemaEstoque.DTOs;

namespace SistemaEstoque.Services
{
    public interface IProdutoService
    {
        Task<ProdutoResponseDTO> CadastrarProduto(ProdutoDTO produtoDto);
        Task<ProdutoResponseDTO> AtualizarProduto(int id, ProdutoDTO produtoDto);
        Task<bool> ExcluirProduto(int id);
        Task<List<ProdutoResponseDTO>> ListarTodosProdutos();
        Task<ProdutoResponseDTO> ObterProdutoPorId(int id);
        Task<ProdutoResponseDTO> ObterProdutoPorSKU(string sku);
        Task<List<ProdutoResponseDTO>> ObterProdutosAbaixoEstoqueMinimo();
        Task<List<ProdutoResponseDTO>> ObterProdutosPorCategoria(int categoria);
    }
}

