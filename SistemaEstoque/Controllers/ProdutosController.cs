using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.DTOs;
using SistemaEstoque.Exceptions;
using SistemaEstoque.Services;

namespace SistemaEstoque.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _produtoService;
        private readonly ILogger<ProdutosController> _logger;

        public ProdutosController(IProdutoService produtoService, ILogger<ProdutosController> logger)
        {
            _produtoService = produtoService;
            _logger = logger;
        }

        /// <summary>
        /// Cadastra um novo produto
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProdutoResponseDTO>> CadastrarProduto([FromBody] ProdutoDTO produtoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var produto = await _produtoService.CadastrarProduto(produtoDto);
                return CreatedAtAction(nameof(ObterProduto), new { id = produto.Id }, produto);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, "Erro de validação ao cadastrar produto");
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar produto");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza um produto existente
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProdutoResponseDTO>> AtualizarProduto(int id, [FromBody] ProdutoDTO produtoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var produto = await _produtoService.AtualizarProduto(id, produtoDto);
                return Ok(produto);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, $"Erro de validação ao atualizar produto ID {id}");
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar produto ID {id}");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Exclui um produto
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> ExcluirProduto(int id)
        {
            try
            {
                await _produtoService.ExcluirProduto(id);
                return NoContent();
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, $"Erro ao excluir produto ID {id}");
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao excluir produto ID {id}");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista todos os produtos
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<ProdutoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProdutoResponseDTO>>> ListarProdutos()
        {
            try
            {
                var produtos = await _produtoService.ListarTodosProdutos();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um produto por ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProdutoResponseDTO>> ObterProduto(int id)
        {
            try
            {
                var produto = await _produtoService.ObterProdutoPorId(id);
                return Ok(produto);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, $"Produto ID {id} não encontrado");
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter produto ID {id}");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um produto por SKU
        /// </summary>
        [HttpGet("sku/{sku}")]
        [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProdutoResponseDTO>> ObterProdutoPorSKU(string sku)
        {
            try
            {
                var produto = await _produtoService.ObterProdutoPorSKU(sku);
                return Ok(produto);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, $"Produto SKU {sku} não encontrado");
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter produto SKU {sku}");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista produtos abaixo do estoque mínimo
        /// </summary>
        [HttpGet("abaixo-estoque-minimo")]
        [ProducesResponseType(typeof(List<ProdutoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProdutoResponseDTO>>> ObterProdutosAbaixoEstoqueMinimo()
        {
            try
            {
                var produtos = await _produtoService.ObterProdutosAbaixoEstoqueMinimo();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter produtos abaixo do estoque mínimo");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }

        /// <summary>
        /// Lista produtos por categoria (0=PERECIVEL, 1=NAO_PERECIVEL)
        /// </summary>
        [HttpGet("categoria/{categoria}")]
        [ProducesResponseType(typeof(List<ProdutoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProdutoResponseDTO>>> ObterProdutosPorCategoria(int categoria)
        {
            try
            {
                var produtos = await _produtoService.ObterProdutosPorCategoria(categoria);
                return Ok(produtos);
            }
            catch (ValidacaoException ex)
            {
                _logger.LogWarning(ex, $"Categoria {categoria} inválida");
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter produtos da categoria {categoria}");
                return StatusCode(500, new { mensagem = "Erro interno no servidor", detalhes = ex.Message });
            }
        }
    }
}