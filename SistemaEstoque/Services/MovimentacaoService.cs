using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Data;
using SistemaEstoque.DTOs;
using SistemaEstoque.Exceptions;
using SistemaEstoque.Models;
using SistemaEstoque.Models.Enums;

namespace SistemaEstoque.Services
{
    public class MovimentacaoService : IMovimentacaoService
    {
        private readonly EstoqueContext _context;
        private readonly ILogger<MovimentacaoService> _logger;

        public MovimentacaoService(EstoqueContext context, ILogger<MovimentacaoService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<MovimentacaoResponseDTO> RegistrarEntrada(MovimentacaoDTO movimentacaoDto)
        {
            return await RegistrarMovimentacao(movimentacaoDto, TipoMovimentacao.ENTRADA);
        }

        public async Task<MovimentacaoResponseDTO> RegistrarSaida(MovimentacaoDTO movimentacaoDto)
        {
            return await RegistrarMovimentacao(movimentacaoDto, TipoMovimentacao.SAIDA);
        }

        private async Task<MovimentacaoResponseDTO> RegistrarMovimentacao(MovimentacaoDTO movimentacaoDto, TipoMovimentacao tipo)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Buscar produto
                var produto = await _context.Produtos.FindAsync(movimentacaoDto.ProdutoId);

                if (produto == null)
                {
                    throw new ValidacaoException($"Produto com ID {movimentacaoDto.ProdutoId} não encontrado");
                }

                // Validar quantidade positiva
                if (movimentacaoDto.Quantidade <= 0)
                {
                    throw new ValidacaoException("A quantidade deve ser maior que zero");
                }

                // Validar dados de produto perecível
                if (produto.Categoria == CategoriaProduto.PERECIVEL)
                {
                    if (string.IsNullOrWhiteSpace(movimentacaoDto.Lote))
                    {
                        throw new ValidacaoException("Produtos perecíveis devem ter lote informado");
                    }

                    if (!movimentacaoDto.DataValidade.HasValue)
                    {
                        throw new ValidacaoException("Produtos perecíveis devem ter data de validade informada");
                    }

                    if (movimentacaoDto.DataValidade.Value.Date < DateTime.Now.Date)
                    {
                        throw new ValidacaoException("Não é permitido movimentar produtos com data de validade vencida");
                    }

                    // Alertar se o produto está próximo do vencimento
                    var diasParaVencer = (movimentacaoDto.DataValidade.Value.Date - DateTime.Now.Date).Days;
                    if (diasParaVencer <= 7 && tipo == TipoMovimentacao.ENTRADA)
                    {
                        _logger.LogWarning($"ALERTA: Produto {produto.Nome} (Lote: {movimentacaoDto.Lote}) vence em {diasParaVencer} dias!");
                    }
                }
                else
                {
                    // Produto não perecível não deve ter lote e validade
                    if (!string.IsNullOrWhiteSpace(movimentacaoDto.Lote) || movimentacaoDto.DataValidade.HasValue)
                    {
                        _logger.LogInformation($"Lote e data de validade ignorados para produto não perecível: {produto.Nome}");
                        movimentacaoDto.Lote = null;
                        movimentacaoDto.DataValidade = null;
                    }
                }

                // Validar estoque suficiente para saída
                if (tipo == TipoMovimentacao.SAIDA)
                {
                    if (produto.SaldoEstoque < movimentacaoDto.Quantidade)
                    {
                        throw new EstoqueException(
                            $"Estoque insuficiente para o produto {produto.Nome}. " +
                            $"Disponível: {produto.SaldoEstoque}, Solicitado: {movimentacaoDto.Quantidade}");
                    }
                }

                // Criar movimentação
                var movimentacao = new MovimentacaoEstoque
                {
                    ProdutoId = movimentacaoDto.ProdutoId,
                    Tipo = tipo,
                    Quantidade = movimentacaoDto.Quantidade,
                    DataMovimentacao = DateTime.Now,
                    Lote = movimentacaoDto.Lote?.ToUpper().Trim(),
                    DataValidade = movimentacaoDto.DataValidade
                };

                _context.MovimentacoesEstoque.Add(movimentacao);

                // Atualizar saldo do produto
                if (tipo == TipoMovimentacao.ENTRADA)
                {
                    produto.SaldoEstoque += movimentacaoDto.Quantidade;
                    _logger.LogInformation($"ENTRADA: {movimentacaoDto.Quantidade} unidades de {produto.Nome}. Novo saldo: {produto.SaldoEstoque}");
                }
                else // SAIDA
                {
                    produto.SaldoEstoque -= movimentacaoDto.Quantidade;
                    _logger.LogInformation($"SAÍDA: {movimentacaoDto.Quantidade} unidades de {produto.Nome}. Novo saldo: {produto.SaldoEstoque}");
                }

                // Verificar se ficou abaixo do estoque mínimo
                if (produto.SaldoEstoque < produto.QuantidadeMinimaEstoque)
                {
                    _logger.LogWarning(
                        $"ALERTA: Produto {produto.Nome} (SKU: {produto.CodigoSKU}) está abaixo do estoque mínimo! " +
                        $"Saldo: {produto.SaldoEstoque}, Mínimo: {produto.QuantidadeMinimaEstoque}");
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ConverterParaDTO(movimentacao, produto.Nome, produto.CodigoSKU);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, $"Erro ao registrar movimentação de {tipo}");
                throw;
            }
        }

        public async Task<List<MovimentacaoResponseDTO>> ListarMovimentacoesPorProduto(int produtoId)
        {
            try
            {
                var movimentacoes = await _context.MovimentacoesEstoque
                    .Include(m => m.Produto)
                    .Where(m => m.ProdutoId == produtoId)
                    .OrderByDescending(m => m.DataMovimentacao)
                    .ToListAsync();

                return movimentacoes.Select(m => ConverterParaDTO(m, m.Produto.Nome, m.Produto.CodigoSKU)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao listar movimentações do produto ID {produtoId}");
                throw;
            }
        }

        public async Task<List<MovimentacaoResponseDTO>> ListarTodasMovimentacoes()
        {
            try
            {
                var movimentacoes = await _context.MovimentacoesEstoque
                    .Include(m => m.Produto)
                    .OrderByDescending(m => m.DataMovimentacao)
                    .Take(100) // Limitar a 100 registros mais recentes
                    .ToListAsync();

                return movimentacoes.Select(m => ConverterParaDTO(m, m.Produto.Nome, m.Produto.CodigoSKU)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar todas as movimentações");
                throw;
            }
        }

        public async Task<List<MovimentacaoResponseDTO>> ListarMovimentacoesPorPeriodo(DateTime dataInicio, DateTime dataFim)
        {
            try
            {
                var movimentacoes = await _context.MovimentacoesEstoque
                    .Include(m => m.Produto)
                    .Where(m => m.DataMovimentacao >= dataInicio && m.DataMovimentacao <= dataFim)
                    .OrderByDescending(m => m.DataMovimentacao)
                    .ToListAsync();

                return movimentacoes.Select(m => ConverterParaDTO(m, m.Produto.Nome, m.Produto.CodigoSKU)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar movimentações por período");
                throw;
            }
        }

        private MovimentacaoResponseDTO ConverterParaDTO(MovimentacaoEstoque movimentacao, string produtoNome, string produtoSKU)
        {
            return new MovimentacaoResponseDTO
            {
                Id = movimentacao.Id,
                Tipo = movimentacao.Tipo.ToString(),
                Quantidade = movimentacao.Quantidade,
                DataMovimentacao = movimentacao.DataMovimentacao,
                Lote = movimentacao.Lote,
                DataValidade = movimentacao.DataValidade,
                ProdutoId = movimentacao.ProdutoId,
                ProdutoNome = produtoNome,
                ProdutoSKU = produtoSKU
            };
        }
    }
}