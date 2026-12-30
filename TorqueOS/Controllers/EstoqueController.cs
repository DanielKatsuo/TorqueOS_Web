using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TorqueOS.Models.Estoque;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.DTOs.Pecas;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize(Policy = "Modulo:Estoque")]
    [Controller]
    public class EstoqueController(
        IPecasService pecasService,
        DataContext context,
        ILogger<EstoqueController> logger) : Controller
    {
        private readonly IPecasService _pecasService = pecasService;
        private readonly DataContext _context = context;
        private readonly ILogger<EstoqueController> _logger = logger;

        public async Task<IActionResult> Index()
        {
            var ativas = _context.Peca.AsNoTracking().Where(p => p.Ativo);

            var categoriasCadastradas = await _context.CategoriaPeca
                .AsNoTracking()
                .Where(c => c.Ativo && !string.IsNullOrEmpty(c.Nome))
                .Select(c => c.Nome)
                .ToListAsync();

            var categoriasPecas = await ativas
                .Where(p => !string.IsNullOrEmpty(p.Categoria))
                .Select(p => p.Categoria)
                .Distinct()
                .ToListAsync();

            var categorias = categoriasCadastradas
                .Concat(categoriasPecas)
                .Select(c => c.Trim())
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var totalItens = await ativas.CountAsync();
            var totalAlerta = await ativas.CountAsync(p => p.QuantidadeAtual <= p.QuantidadeMinima);
            var valorCustoTotal = await ativas.SumAsync(p => (decimal?)(p.QuantidadeAtual * p.PrecoCusto)) ?? 0m;
            var valorVendaTotal = await ativas.SumAsync(p => (decimal?)(p.QuantidadeAtual * p.PrecoVenda)) ?? 0m;

            var viewModel = new EstoqueDashboardViewModel
            {
                TotalItensCadastrados = totalItens,
                TotalItensEmAlerta = totalAlerta,
                ValorTotalCustoEstoque = valorCustoTotal,
                ValorTotalVendaEstoque = valorVendaTotal,
                CategoriasDisponiveis = categorias
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> ObterTabela(int pagina = 1, string? termoPesquisa = null, string? categoria = null, bool apenasAbaixoDoMinimo = false)
        {
            try
            {
                pagina = Math.Max(1, pagina);
                int tamanhoPagina = 10;
                var pecas = (await _pecasService.ObterTodas(termoPesquisa, categoria, apenasAbaixoDoMinimo)).ToList();

                var totalItens = pecas.Count;
                var itensPaginados = pecas
                    .Skip((pagina - 1) * tamanhoPagina)
                    .Take(tamanhoPagina)
                    .Select(p => new PecaTabelaViewModel
                    {
                        ID_Peca = p.ID_Peca,
                        CodigoSKU = p.CodigoSKU,
                        Nome = p.Nome,
                        Categoria = p.Categoria,
                        UnidadeMedida = p.UnidadeMedida,
                        QuantidadeAtual = p.QuantidadeAtual,
                        QuantidadeMinima = p.QuantidadeMinima,
                        PrecoCusto = p.PrecoCusto,
                        PrecoVenda = p.PrecoVenda
                    })
                    .ToList();

                var viewModel = new PaginacaoTabela<PecaTabelaViewModel>
                {
                    Itens = itensPaginados,
                    PaginaAtual = pagina,
                    TotalPaginas = (int)Math.Ceiling(totalItens / (double)tamanhoPagina)
                };

                return PartialView("../Estoque/Partials/_PartialTabela", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter tabela de estoque.");
                return StatusCode(500, "Erro ao carregar a tabela de estoque.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CadastrarPeca(CadastrarPecaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            try
            {
                var dto = new CadastrarPecaDTO
                {
                    CodigoSKU = model.CodigoSKU,
                    Nome = model.Nome,
                    Categoria = model.Categoria,
                    UnidadeMedida = model.UnidadeMedida,
                    QuantidadeAtual = model.QuantidadeAtual,
                    QuantidadeMinima = model.QuantidadeMinima,
                    PrecoCusto = model.PrecoCusto,
                    PrecoVenda = model.PrecoVenda,
                    GerarDespesaEstoqueInicial = model.GerarDespesaEstoqueInicial,
                    FormaPagamento = model.FormaPagamento,
                    JaPago = model.JaPago,
                    DataVencimento = model.DataVencimento.HasValue ? DateOnly.FromDateTime(model.DataVencimento.Value) : null
                };

                int? usuarioId = ObterUsuarioIdLogado();
                var strategy = _context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync();
                    await _pecasService.CadastrarPeca(dto, usuarioId);
                    await tx.CommitAsync();
                });

                return Json(new { success = true, message = "Peça cadastrada com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar peça.");
                return Json(new { success = false, message = "Não foi possível cadastrar a peça no momento." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterParaEdicao(int id)
        {
            var peca = await _pecasService.ObterPorId(id);
            if (peca == null) return NotFound("Peça não encontrada.");

            return Json(new
            {
                iD_Peca = peca.ID_Peca,
                codigoSKU = peca.CodigoSKU,
                nome = peca.Nome,
                categoria = peca.Categoria,
                unidadeMedida = peca.UnidadeMedida,
                quantidadeAtual = peca.QuantidadeAtual,
                quantidadeMinima = peca.QuantidadeMinima,
                precoCusto = peca.PrecoCusto,
                precoVenda = peca.PrecoVenda,
                ativo = peca.Ativo
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarEdicao(int id, CadastrarPecaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            try
            {
                var dto = new EditarPecaDTO
                {
                    ID_Peca = id,
                    CodigoSKU = model.CodigoSKU,
                    Nome = model.Nome,
                    Categoria = model.Categoria,
                    UnidadeMedida = model.UnidadeMedida,
                    QuantidadeMinima = model.QuantidadeMinima,
                    PrecoCusto = model.PrecoCusto,
                    PrecoVenda = model.PrecoVenda,
                    Ativo = model.Ativo
                };

                var ok = await _pecasService.AtualizarPeca(id, dto);
                if (ok)
                {
                    return Json(new { success = true, message = "Peça atualizada com sucesso!" });
                }
                return Json(new { success = false, message = "Peça não encontrada para atualização." });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar peça {Id}.", id);
                return Json(new { success = false, message = "Não foi possível atualizar a peça no momento." });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                var ok = await _pecasService.ExcluirPeca(id);
                if (ok)
                {
                    return Json(new { success = true, message = "Peça desativada com sucesso!" });
                }
                return Json(new { success = false, message = "Peça não encontrada para exclusão." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir peça {Id}.", id);
                return Json(new { success = false, message = "Não foi possível desativar a peça no momento." });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Movimentar(MovimentarEstoqueViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            try
            {
                var dto = new MovimentarEstoqueDTO
                {
                    ID_Peca = model.ID_Peca,
                    Tipo = model.Tipo,
                    Quantidade = model.Quantidade,
                    NovoPrecoCusto = model.NovoPrecoCusto,
                    Observacao = model.Observacao,
                    ID_Usuario = ObterUsuarioIdLogado(),
                    GerarLancamentoFinanceiro = model.GerarLancamentoFinanceiro,
                    ValorUnitarioVenda = model.ValorUnitarioVenda,
                    FormaPagamento = model.FormaPagamento,
                    JaPago = model.JaPago,
                    DataVencimento = model.DataVencimento.HasValue ? DateOnly.FromDateTime(model.DataVencimento.Value) : null
                };

                bool ok = false;
                var strategy = _context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync();
                    ok = await _pecasService.MovimentarEstoque(dto);
                    await tx.CommitAsync();
                });

                if (ok)
                {
                    var msgFinanceiro = dto.GerarLancamentoFinanceiro
                        ? (dto.Tipo == TipoMovimentacao.Entrada ? " e despesa lançada no Financeiro!" : " e receita lançada no Financeiro!")
                        : "!";
                    return Json(new { success = true, message = $"Movimentação de estoque realizada com sucesso{msgFinanceiro}" });
                }
                return Json(new { success = false, message = "Falha ao registrar movimentação." });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao movimentar estoque da peça {Id}.", model.ID_Peca);
                return Json(new { success = false, message = "Não foi possível registrar a movimentação no momento." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterHistorico(int id)
        {
            try
            {
                var historico = await _pecasService.ObterHistorico(id);
                return Json(historico.Select(h => new
                {
                    id_Movimentacao = h.ID_Movimentacao,
                    tipo = h.Tipo.ToString(),
                    quantidade = h.Quantidade,
                    saldoAnterior = h.SaldoAnterior,
                    saldoPosterior = h.SaldoPosterior,
                    id_Servico = h.ID_Servico,
                    observacao = h.Observacao ?? "-",
                    usuarioNome = h.UsuarioNome ?? "Sistema",
                    dataMovimentacao = h.DataMovimentacao.ToString("dd/MM/yyyy HH:mm")
                }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter histórico da peça {Id}.", id);
                return BadRequest("Não foi possível carregar o histórico.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterPecasAutocomplete(string? termo)
        {
            try
            {
                var pecas = await _pecasService.ObterParaAutocomplete(termo);
                return Json(pecas.Select(p => new
                {
                    id = p.ID_Peca,
                    sku = p.CodigoSKU,
                    nome = p.Nome,
                    categoria = p.Categoria,
                    unidade = p.UnidadeMedida,
                    precoVenda = p.PrecoVenda,
                    precoCusto = p.PrecoCusto,
                    quantidadeAtual = p.QuantidadeAtual,
                    estaAbaixoDoMinimo = p.EstaAbaixoDoMinimo
                }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no autocomplete de peças.");
                return BadRequest("Não foi possível buscar peças.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterCategorias()
        {
            try
            {
                var cadastradas = await _context.CategoriaPeca
                    .AsNoTracking()
                    .Where(c => c.Ativo && !string.IsNullOrEmpty(c.Nome))
                    .OrderBy(c => c.Nome)
                    .Select(c => new { id = c.ID_Categoria, nome = c.Nome })
                    .ToListAsync();

                var nomesExistentes = new HashSet<string>(
                    cadastradas.Select(c => c.nome.Trim()),
                    StringComparer.OrdinalIgnoreCase);

                var legadas = await _context.Peca
                    .AsNoTracking()
                    .Where(p => p.Ativo && !string.IsNullOrEmpty(p.Categoria))
                    .Select(p => p.Categoria)
                    .Distinct()
                    .ToListAsync();

                var resultado = cadastradas.ToList();
                foreach (var nome in legadas.Select(n => n.Trim()).Where(n => !string.IsNullOrEmpty(n)))
                {
                    if (nomesExistentes.Add(nome))
                    {
                        resultado.Add(new { id = 0, nome });
                    }
                }

                return Json(resultado.OrderBy(c => c.nome, StringComparer.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter categorias de produtos.");
                return StatusCode(500, "Não foi possível carregar as categorias.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CadastrarCategoria([FromForm] string? nome)
        {
            var nomeLimpo = (nome ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(nomeLimpo))
            {
                return Json(new { success = false, message = "Informe o nome da categoria." });
            }

            if (nomeLimpo.Length > 60)
            {
                return Json(new { success = false, message = "O nome da categoria deve ter no máximo 60 caracteres." });
            }

            try
            {
                var nomeLower = nomeLimpo.ToLower();
                var existente = await _context.CategoriaPeca
                    .FirstOrDefaultAsync(c => c.Nome.ToLower() == nomeLower);

                if (existente != null)
                {
                    if (existente.Ativo)
                    {
                        return Json(new { success = false, message = $"A categoria \"{existente.Nome}\" já está cadastrada." });
                    }

                    existente.Nome = nomeLimpo;
                    existente.Ativo = true;
                    _context.CategoriaPeca.Update(existente);
                    await _context.SaveChangesAsync();

                    return Json(new
                    {
                        success = true,
                        message = "Categoria reativada com sucesso!",
                        categoria = new { id = existente.ID_Categoria, nome = existente.Nome }
                    });
                }

                var novaCategoria = new CategoriaPeca
                {
                    Nome = nomeLimpo,
                    Ativo = true,
                    DataCriacao = DateTime.UtcNow
                };

                await _context.CategoriaPeca.AddAsync(novaCategoria);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Categoria cadastrada com sucesso!",
                    categoria = new { id = novaCategoria.ID_Categoria, nome = novaCategoria.Nome }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar categoria de produto.");
                return Json(new { success = false, message = "Não foi possível cadastrar a categoria no momento." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirCategoria(int id)
        {
            if (id <= 0)
            {
                return Json(new { success = false, message = "Categoria inválida." });
            }

            try
            {
                var categoria = await _context.CategoriaPeca.FirstOrDefaultAsync(c => c.ID_Categoria == id);
                if (categoria == null)
                {
                    return Json(new { success = false, message = "Categoria não encontrada." });
                }

                categoria.Ativo = false;
                _context.CategoriaPeca.Update(categoria);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Categoria removida com sucesso!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover categoria {Id}.", id);
                return Json(new { success = false, message = "Não foi possível remover a categoria no momento." });
            }
        }

        private int? ObterUsuarioIdLogado()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out int id))
            {
                return id;
            }
            return null;
        }
    }
}
