using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.DTOs;
using SistemaEstoque.Services;

namespace SistemaEstoque.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelatoriosController : ControllerBase
    {
        private readonly IRelatorioService _relatorioService;
        private readonly ILogger<RelatoriosController> _logger;

        public RelatoriosController(IRelatorioService relatorioService, ILogger<RelatoriosController> logger)
        {
            _relatorioService = relatorioService;
            _logger = logger;
        }

        /// <summary>
        /// Calcula o valor total do estoque
        /// </summary>
        [HttpGet("valor-total-estoque")]
        [ProducesResponseType(typeof(ValorTotalEstoqueDTO), StatusCodes.Status200OK)]
        public async Task<ActionResult<ValorTotalEstoqueDTO>> ObterValorTotalEstoque()
        {
            try
            {
                var valorTotal = await _relatorioService.CalcularValorTotalEstoque();
                return Ok(valorTotal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao calcular valor total do estoque");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista produtos que vencerão em até 7 dias
        /// </summary>
        [HttpGet("produtos-vencendo")]
        [ProducesResponseType(typeof(List<ProdutoVencendoDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProdutoVencendoDTO>>> ObterProdutosVencendo()
        {
            try
            {
                var produtos = await _relatorioService.ListarProdutosVencendoEm7Dias();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos vencendo");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista produtos abaixo do estoque mínimo
        /// </summary>
        [HttpGet("produtos-abaixo-estoque")]
        [ProducesResponseType(typeof(List<ProdutoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProdutoResponseDTO>>> ObterProdutosAbaixoEstoque()
        {
            try
            {
                var produtos = await _relatorioService.ListarProdutosAbaixoEstoqueMinimo();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos abaixo do estoque");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Obtém todos os alertas do sistema (estoque baixo + produtos vencendo)
        /// </summary>
        [HttpGet("alertas")]
        [ProducesResponseType(typeof(AlertaEstoqueDTO), StatusCodes.Status200OK)]
        public async Task<ActionResult<AlertaEstoqueDTO>> ObterAlertasGerais()
        {
            try
            {
                var alertas = await _relatorioService.ObterAlertasGerais();
                return Ok(alertas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter alertas gerais");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }
    }
}