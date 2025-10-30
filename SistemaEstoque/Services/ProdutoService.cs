using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Data;
using SistemaEstoque.DTOs;
using SistemaEstoque.Exceptions;
using SistemaEstoque.Models;
using SistemaEstoque.Models.Enums;

namespace SistemaEstoque.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly EstoqueContext _context;
        private readonly ILogger<ProdutoService> _logger;

        public ProdutoService(EstoqueContext context, ILogger<ProdutoService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ProdutoResponseDTO> CadastrarProduto(ProdutoDTO produtoDto)
        {
            try
            {
                // Validar se SKU já existe
                var skuExiste = await _context.Produtos
                    .AnyAsync(p => p.CodigoSKU.ToUpper() == produtoDto.CodigoSKU.ToUpper());

                if (skuExiste)
                {
                    throw new ValidacaoException($"Já existe um produto com o SKU {produtoDto.CodigoSKU}");
                }

                // Validações adicionais
                if (string.IsNullOrWhiteSpace(produtoDto.Nome))
                {
                    throw new ValidacaoException("Nome do produto é obrigatório");
                }

                if (produtoDto.PrecoUnitario <= 0)
                {
                    throw new ValidacaoException("Preço unitário deve ser maior que zero");
                }

                if (produtoDto.QuantidadeMinimaEstoque < 0)
                {
                    throw new ValidacaoException("Quantidade mínima em estoque não pode ser negativa");
                }

                var produto = new Produto
                {
                    CodigoSKU = produtoDto.CodigoSKU.ToUpper().Trim(),
                    Nome = produtoDto.Nome.Trim(),
                    Categoria = produtoDto.Categoria,
                    PrecoUnitario = produtoDto.PrecoUnitario,
                    QuantidadeMinimaEstoque = produtoDto.QuantidadeMinimaEstoque,
                    DataCriacao = DateTime.Now,
                    SaldoEstoque = 0
                };

                _context.Produtos.Add(produto);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Produto cadastrado com sucesso: {produto.CodigoSKU} - {produto.Nome}");

                return ConverterParaDTO(produto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar produto");
                throw;
            }
        }

        public async Task<ProdutoResponseDTO> AtualizarProduto(int id, ProdutoDTO produtoDto)
        {
            try
            {
                var produto = await _context.Produtos.FindAsync(id);

                if (produto == null)
                {
                    throw new ValidacaoException($"Produto com ID {id} não encontrado");
                }

                // Verificar se o novo SKU já existe em outro produto
                var skuExiste = await _context.Produtos
                    .AnyAsync(p => p.CodigoSKU.ToUpper() == produtoDto.CodigoSKU.ToUpper() && p.Id != id);

                if (skuExiste)
                {
                    throw new ValidacaoException($"Já existe outro produto com o SKU {produtoDto.CodigoSKU}");
                }

                produto.CodigoSKU = produtoDto.CodigoSKU.ToUpper().Trim();
                produto.Nome = produtoDto.Nome.Trim();
                produto.Categoria = produtoDto.Categoria;
                produto.PrecoUnitario = produtoDto.PrecoUnitario;
                produto.QuantidadeMinimaEstoque = produtoDto.QuantidadeMinimaEstoque;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Produto atualizado: {produto.CodigoSKU}");

                return ConverterParaDTO(produto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar produto ID {id}");
                throw;
            }
        }

        public async Task<bool> ExcluirProduto(int id)
        {
            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Movimentacoes)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (produto == null)
                {
                    throw new ValidacaoException($"Produto com ID {id} não encontrado");
                }

                // Verificar se há movimentações
                if (produto.Movimentacoes.Any())
                {
                    throw new ValidacaoException(
                        "Não é possível excluir um produto que possui movimentações de estoque. " +
                        "Considere desativar o produto ao invés de excluí-lo.");
                }

                _context.Produtos.Remove(produto);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Produto excluído: {produto.CodigoSKU}");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao excluir produto ID {id}");
                throw;
            }
        }

        public async Task<List<ProdutoResponseDTO>> ListarTodosProdutos()
        {
            try
            {
                var produtos = await _context.Produtos
                    .OrderBy(p => p.Nome)
                    .ToListAsync();

                return produtos.Select(p => ConverterParaDTO(p)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos");
                throw;
            }
        }

        public async Task<ProdutoResponseDTO> ObterProdutoPorId(int id)
        {
            try
            {
                var produto = await _context.Produtos.FindAsync(id);

                if (produto == null)
                {
                    throw new ValidacaoException($"Produto com ID {id} não encontrado");
                }

                return ConverterParaDTO(produto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter produto ID {id}");
                throw;
            }
        }

        public async Task<ProdutoResponseDTO> ObterProdutoPorSKU(string sku)
        {
            try
            {
                var produto = await _context.Produtos
                    .FirstOrDefaultAsync(p => p.CodigoSKU.ToUpper() == sku.ToUpper());

                if (produto == null)
                {
                    throw new ValidacaoException($"Produto com SKU {sku} não encontrado");
                }

                return ConverterParaDTO(produto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter produto SKU {sku}");
                throw;
            }
        }

        public async Task<List<ProdutoResponseDTO>> ObterProdutosAbaixoEstoqueMinimo()
        {
            try
            {
                var produtos = await _context.Produtos
                    .Where(p => p.SaldoEstoque < p.QuantidadeMinimaEstoque)
                    .OrderBy(p => p.SaldoEstoque)
                    .ToListAsync();

                return produtos.Select(p => ConverterParaDTO(p)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter produtos abaixo do estoque mínimo");
                throw;
            }
        }

        public async Task<List<ProdutoResponseDTO>> ObterProdutosPorCategoria(int categoria)
        {
            try
            {
                if (!Enum.IsDefined(typeof(CategoriaProduto), categoria))
                {
                    throw new ValidacaoException("Categoria inválida");
                }

                var produtos = await _context.Produtos
                    .Where(p => (int)p.Categoria == categoria)
                    .OrderBy(p => p.Nome)
                    .ToListAsync();

                return produtos.Select(p => ConverterParaDTO(p)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter produtos da categoria {categoria}");
                throw;
            }
        }

        private ProdutoResponseDTO ConverterParaDTO(Produto produto)
        {
            return new ProdutoResponseDTO
            {
                Id = produto.Id,
                CodigoSKU = produto.CodigoSKU,
                Nome = produto.Nome,
                Categoria = produto.Categoria.ToString(),
                PrecoUnitario = produto.PrecoUnitario,
                QuantidadeMinimaEstoque = produto.QuantidadeMinimaEstoque,
                SaldoEstoque = produto.SaldoEstoque,
                DataCriacao = produto.DataCriacao,
                AbaixoEstoqueMinimo = produto.SaldoEstoque < produto.QuantidadeMinimaEstoque,
                ValorTotalEstoque = produto.SaldoEstoque * produto.PrecoUnitario
            };
        }
    }
}
