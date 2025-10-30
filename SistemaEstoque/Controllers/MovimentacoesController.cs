using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.DTOs;
using SistemaEstoque.Exceptions;
using SistemaEstoque.Services;

namespace SistemaEstoque.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentacoesController : ControllerBase
    {
        private readonly IMovimentacaoService _movimentacaoService;
        private readonly ILogger<MovimentacoesController> _logger;

        public MovimentacoesController(IMovimentacaoService movimentacaoService, ILogger<MovimentacoesController> logger)
        {
            _movimentacaoService = movimentacaoService;
            _logger = logger;
        }

        /// <summary>
        /// Registra uma entrada de estoque
        /// </summary>
        [HttpPost("entrada")]
        [ProducesResponseType(typeof(MovimentacaoResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MovimentacaoResponseDTO>> RegistrarEntrada([FromBody] MovimentacaoDTO movimentacaoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var movimentacao = await _movimentacaoService.RegistrarEntrada(movimentacaoDto);
                return CreatedAtAction(nameof(ListarMovimentacoes), new { produtoId = movimentacao.ProdutoId }, movimentacao);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, "Erro de validação ao registrar entrada");
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (EstoqueException ex)
            {
                _logger.LogWarning(ex, "Erro de estoque ao registrar entrada");
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao registrar entrada");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Registra uma saída de estoque
        /// </summary>
        [HttpPost("saida")]
        [ProducesResponseType(typeof(MovimentacaoResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MovimentacaoResponseDTO>> RegistrarSaida([FromBody] MovimentacaoDTO movimentacaoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var movimentacao = await _movimentacaoService.RegistrarSaida(movimentacaoDto);
                return CreatedAtAction(nameof(ListarMovimentacoes), new { produtoId = movimentacao.ProdutoId }, movimentacao);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, "Erro de validação ao registrar saída");
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (EstoqueException ex)
            {
                _logger.LogWarning(ex, "Erro de estoque ao registrar saída");
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao registrar saída");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista todas as movimentações (últimas 100)
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<MovimentacaoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<MovimentacaoResponseDTO>>> ListarTodasMovimentacoes()
        {
            try
            {
                var movimentacoes = await _movimentacaoService.ListarTodasMovimentacoes();
                return Ok(movimentacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar movimentações");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista movimentações de um produto específico
        /// </summary>
        [HttpGet("produto/{produtoId}")]
        [ProducesResponseType(typeof(List<MovimentacaoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<MovimentacaoResponseDTO>>> ListarMovimentacoes(int produtoId)
        {
            try
            {
                var movimentacoes = await _movimentacaoService.ListarMovimentacoesPorProduto(produtoId);
                return Ok(movimentacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao listar movimentações do produto ID {produtoId}");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista movimentações por período
        /// </summary>
        [HttpGet("periodo")]
        [ProducesResponseType(typeof(List<MovimentacaoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<MovimentacaoResponseDTO>>> ListarMovimentacoesPorPeriodo(
            [FromQuery] DateTime dataInicio,
            [FromQuery] DateTime dataFim)
        {
            try
            {
                if (dataInicio > dataFim)
                {
                    return BadRequest(new { mensagem = "Data de início não pode ser maior que data fim" });
                }

                var movimentacoes = await _movimentacaoService.ListarMovimentacoesPorPeriodo(dataInicio, dataFim);
                return Ok(movimentacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar movimentações por período");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }
    }
}