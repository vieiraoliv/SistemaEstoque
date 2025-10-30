using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Data;
using SistemaEstoque.DTOs;
using SistemaEstoque.Models.Enums;

namespace SistemaEstoque.Services
{
    public class RelatorioService : IRelatorioService
    {
        private readonly EstoqueContext _context;
        private readonly ILogger<RelatorioService> _logger;

        public RelatorioService(EstoqueContext context, ILogger<RelatorioService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ValorTotalEstoqueDTO> CalcularValorTotalEstoque()
        {
            try
            {
                var produtos = await _context.Produtos.ToListAsync();

                var valorTotal = produtos.Sum(p => p.SaldoEstoque * p.PrecoUnitario);
                var totalItens = produtos.Sum(p => p.SaldoEstoque);

                _logger.LogInformation($"Valor total do estoque calculado: R$ {valorTotal:N2}");

                return new ValorTotalEstoqueDTO
                {
                    ValorTotal = valorTotal,
                    TotalProdutos = produtos.Count,
                    TotalItensEstoque = totalItens,
                    DataCalculo = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao calcular valor total do estoque");
                throw;
            }
        }

        public async Task<List<ProdutoVencendoDTO>> ListarProdutosVencendoEm7Dias()
        {
            try
            {
                var dataLimite = DateTime.Now.Date.AddDays(7);
                var dataAtual = DateTime.Now.Date;

                var produtosVencendo = await _context.MovimentacoesEstoque
                    .Include(m => m.Produto)
                    .Where(m => m.Produto.Categoria == CategoriaProduto.PERECIVEL
                        && m.DataValidade.HasValue
                        && m.DataValidade.Value.Date >= dataAtual
                        && m.DataValidade.Value.Date <= dataLimite
                        && m.Tipo == TipoMovimentacao.ENTRADA)
                    .GroupBy(m => new { m.Produto.Id, m.Produto.Nome, m.Produto.CodigoSKU, m.Lote, m.DataValidade })
                    .Select(g => new ProdutoVencendoDTO
                    {
                        Id = g.Key.Id,
                        Nome = g.Key.Nome,
                        CodigoSKU = g.Key.CodigoSKU,
                        Lote = g.Key.Lote ?? "",
                        DataValidade = g.Key.DataValidade!.Value,
                        DiasParaVencer = EF.Functions.DateDiffDay(dataAtual, g.Key.DataValidade!.Value),
                        QuantidadeEstoque = g.Sum(m => m.Quantidade)
                    })
                    .OrderBy(p => p.DataValidade)
                    .ToListAsync();

                _logger.LogInformation($"Encontrados {produtosVencendo.Count} produtos vencendo em até 7 dias");

                return produtosVencendo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos vencendo em 7 dias");
                throw;
            }
        }

        public async Task<List<ProdutoResponseDTO>> ListarProdutosAbaixoEstoqueMinimo()
        {
            try
            {
                var produtos = await _context.Produtos
                    .Where(p => p.SaldoEstoque < p.QuantidadeMinimaEstoque)
                    .OrderBy(p => p.SaldoEstoque)
                    .ToListAsync();

                _logger.LogInformation($"Encontrados {produtos.Count} produtos abaixo do estoque mínimo");

                return produtos.Select(p => new ProdutoResponseDTO
                {
                    Id = p.Id,
                    CodigoSKU = p.CodigoSKU,
                    Nome = p.Nome,
                    Categoria = p.Categoria.ToString(),
                    PrecoUnitario = p.PrecoUnitario,
                    QuantidadeMinimaEstoque = p.QuantidadeMinimaEstoque,
                    SaldoEstoque = p.SaldoEstoque,
                    DataCriacao = p.DataCriacao,
                    AbaixoEstoqueMinimo = true,
                    ValorTotalEstoque = p.SaldoEstoque * p.PrecoUnitario
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar produtos abaixo do estoque mínimo");
                throw;
            }
        }

        public async Task<AlertaEstoqueDTO> ObterAlertasGerais()
        {
            try
            {
                var produtosAbaixoMinimo = await ListarProdutosAbaixoEstoqueMinimo();
                var produtosVencendo = await ListarProdutosVencendoEm7Dias();

                return new AlertaEstoqueDTO
                {
                    TotalProdutosAbaixoMinimo = produtosAbaixoMinimo.Count,
                    TotalProdutosVencendo = produtosVencendo.Count,
                    ProdutosAbaixoMinimo = produtosAbaixoMinimo,
                    ProdutosVencendo = produtosVencendo
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter alertas gerais");
                throw;
            }
        }
    }
}