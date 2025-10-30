using SistemaEstoque.DTOs;

namespace SistemaEstoque.Services
{
    public interface IMovimentacaoService
    {
        Task<MovimentacaoResponseDTO> RegistrarEntrada(MovimentacaoDTO movimentacaoDto);
        Task<MovimentacaoResponseDTO> RegistrarSaida(MovimentacaoDTO movimentacaoDto);
        Task<List<MovimentacaoResponseDTO>> ListarMovimentacoesPorProduto(int produtoId);
        Task<List<MovimentacaoResponseDTO>> ListarTodasMovimentacoes();
        Task<List<MovimentacaoResponseDTO>> ListarMovimentacoesPorPeriodo(DateTime dataInicio, DateTime dataFim);
    }
}