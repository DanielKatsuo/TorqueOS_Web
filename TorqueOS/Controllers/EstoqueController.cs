using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TorqueOS.Models.Estoque;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.DTOs.Pecas;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize]
    [Controller]
    public class EstoqueController(IPecasService pecasService, DataContext context) : Controller
    {
        private readonly IPecasService _pecasService = pecasService;
        private readonly DataContext _context = context;

        public async Task<IActionResult> Index()
        {
            var todasPecas = (await _pecasService.ObterTodas()).ToList();

            var categorias = await _context.Peca
                .Where(p => p.Ativo && !string.IsNullOrEmpty(p.Categoria))
                .Select(p => p.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var totalItens = todasPecas.Count;
            var totalAlerta = todasPecas.Count(p => p.EstaAbaixoDoMinimo);
            var valorCustoTotal = todasPecas.Sum(p => p.QuantidadeAtual * p.PrecoCusto);
            var valorVendaTotal = todasPecas.Sum(p => p.QuantidadeAtual * p.PrecoVenda);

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
                return StatusCode(500, ex.Message);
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
                    PrecoVenda = model.PrecoVenda
                };

                int? usuarioId = ObterUsuarioIdLogado();
                await _pecasService.CadastrarPeca(dto, usuarioId);

                return Json(new { success = true, message = "Peça cadastrada com sucesso!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Erro ao cadastrar peça: {ex.Message}" });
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
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Erro ao atualizar: {ex.Message}" });
            }
        }

        [HttpPost]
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
                return Json(new { success = false, message = $"Erro ao excluir: {ex.Message}" });
            }
        }

        [HttpPost]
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
                    ID_Usuario = ObterUsuarioIdLogado()
                };

                var ok = await _pecasService.MovimentarEstoque(dto);
                if (ok)
                {
                    return Json(new { success = true, message = "Movimentação de estoque realizada com sucesso!" });
                }
                return Json(new { success = false, message = "Falha ao registrar movimentação." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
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
                return BadRequest(ex.Message);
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
                return BadRequest(ex.Message);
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
