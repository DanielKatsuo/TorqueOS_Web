using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS.Models;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.Entities;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize(Policy = "Modulo:Veiculos")]
    [Controller]
    public class VeiculosController(DataContext context, ILogger<VeiculosController> logger) : Controller
    {
        private readonly DataContext _context = context;
        private readonly ILogger<VeiculosController> _logger = logger;

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ObterTabela(int pagina = 1, string? termoPesquisa = null)
        {
            try
            {
                pagina = Math.Max(1, pagina);
                int tamanhoPagina = 10;
                var query = _context.Veiculo.Include(v => v.ID_Cliente).AsNoTracking();

                if (!string.IsNullOrEmpty(termoPesquisa))
                {
                    var term = termoPesquisa.ToLower();
                    query = query.Where(v => v.Placa.ToLower().Contains(term) || 
                                             v.Modelo.ToLower().Contains(term) || 
                                             v.Marca.ToLower().Contains(term) ||
                                             (v.ID_Cliente != null && v.ID_Cliente.Nome.ToLower().Contains(term)));
                }

                var totalVeiculos = await query.CountAsync();
                var itens = await query.OrderBy(v => v.ID_Veiculo)
                                      .Skip((pagina - 1) * tamanhoPagina)
                                      .Take(tamanhoPagina)
                                      .ToListAsync();

                var viewModel = new PaginacaoTabela<TorqueOS_Domain.Entities.Veiculos>
                {
                    Itens = itens,
                    PaginaAtual = pagina,
                    TotalPaginas = (int)Math.Ceiling(totalVeiculos / (double)tamanhoPagina)
                };

                return PartialView("../Veiculos/Partials/_PartialTabela", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar tabela de veículos.");
                return StatusCode(500, "Não foi possível carregar os veículos no momento.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Cadastrar(int? id_cliente = null)
        {
            ViewData["Title"] = "Veículos";
            ViewData["Subtitle"] = "Cadastrar Veículo";
            ViewData["ActionDestino"] = "/Veiculos/Cadastrar";
            
            var model = new VeiculoInsertViewModel();
            if (id_cliente.HasValue)
            {
                model.ID_Cliente = id_cliente.Value;
                var cliente = await _context.Cliente.AsNoTracking().FirstOrDefaultAsync(c => c.ID_Cliente == id_cliente.Value);
                if (cliente != null)
                {
                    ViewBag.NomeCliente = cliente.Nome;
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(VeiculoInsertViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var erros = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return BadRequest(string.IsNullOrWhiteSpace(erros) ? "Dados inválidos." : erros);
                }

                var cliente = await _context.Cliente.FirstOrDefaultAsync(c => c.ID_Cliente == model.ID_Cliente);
                if (cliente == null)
                {
                    return BadRequest("Cliente não encontrado.");
                }

                var placaLimpa = model.Placa?.ToUpper().Trim();

                var veiculo = new TorqueOS_Domain.Entities.Veiculos
                {
                    ID_Cliente = cliente,
                    Placa = placaLimpa,
                    Marca = model.Marca?.Trim(),
                    Modelo = model.Modelo?.Trim(),
                    Ano = model.Ano?.Trim(),
                    Usuario = User.Identity?.Name ?? "admin"
                };

                _context.Veiculo.Add(veiculo);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    id = veiculo.ID_Veiculo,
                    descricao = $"{veiculo.Marca} {veiculo.Modelo} - {veiculo.Placa}".Trim(),
                    placa = veiculo.Placa,
                    marca = veiculo.Marca,
                    modelo = veiculo.Modelo,
                    clienteId = cliente.ID_Cliente,
                    clienteNome = cliente.Nome
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Prontuario(int id)
        {
            try
            {
                var veiculo = await _context.Veiculo
                    .Include(v => v.ID_Cliente)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(v => v.ID_Veiculo == id);

                if (veiculo == null)
                {
                    return NotFound();
                }

                var servicos = await _context.Servico
                    .Include(s => s.ID_Cliente)
                    .Where(s => s.ID_Veiculo != null && s.ID_Veiculo.ID_Veiculo == id)
                    .OrderByDescending(s => s.Dt_Entrada)
                    .AsNoTracking()
                    .ToListAsync();

                var servicoIds = servicos.Select(s => s.ID_Servico).ToList();
                var itens = await _context.ItemServico
                    .Where(i => i.ID_Servico != null && servicoIds.Contains(i.ID_Servico.ID_Servico))
                    .AsNoTracking()
                    .ToListAsync();

                var itensPorServico = itens.GroupBy(i => i.ID_Servico!.ID_Servico)
                    .ToDictionary(g => g.Key, g => g.Sum(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0)));

                ViewBag.Servicos = servicos;
                ViewBag.TotaisPorServico = itensPorServico;

                ViewData["Title"] = "Prontuário do Veículo";
                ViewData["Subtitle"] = $"Histórico técnico e ordens de serviço de {veiculo.Marca} {veiculo.Modelo} ({veiculo.Placa})";

                return View(veiculo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditarVeiculo(int id)
        {
            try
            {
                var veiculo = await _context.Veiculo.Include(v => v.ID_Cliente).FirstOrDefaultAsync(v => v.ID_Veiculo == id);
                if (veiculo == null)
                {
                    return NotFound();
                }

                ViewData["Title"] = "Veículos";
                ViewData["Subtitle"] = "Editar Veículo";
                ViewData["ActionDestino"] = "/Veiculos/SalvarAlteracaoVeiculo";
                ViewBag.NomeCliente = veiculo.ID_Cliente?.Nome ?? "";

                var model = new VeiculoInsertViewModel
                {
                    ID_Veiculo = veiculo.ID_Veiculo,
                    ID_Cliente = veiculo.ID_Cliente?.ID_Cliente,
                    Placa = veiculo.Placa,
                    Marca = veiculo.Marca,
                    Modelo = veiculo.Modelo,
                    Ano = veiculo.Ano
                };

                return View("../Veiculos/Editar", model);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SalvarAlteracaoVeiculo(VeiculoInsertViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var veiculo = await _context.Veiculo.FirstOrDefaultAsync(v => v.ID_Veiculo == model.ID_Veiculo);
                if (veiculo == null)
                {
                    return NotFound("Veículo não encontrado");
                }

                var cliente = await _context.Cliente.FirstOrDefaultAsync(c => c.ID_Cliente == model.ID_Cliente);
                if (cliente == null)
                {
                    return BadRequest("Cliente não encontrado.");
                }

                veiculo.ID_Cliente = cliente;
                veiculo.Placa = model.Placa?.ToUpper().Trim();
                veiculo.Marca = model.Marca?.Trim();
                veiculo.Modelo = model.Modelo?.Trim();
                veiculo.Ano = model.Ano?.Trim();

                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExcluirVeiculo(int id)
        {
            try
            {
                var veiculo = await _context.Veiculo.FindAsync(id);
                if (veiculo == null)
                {
                    return NotFound();
                }

                var possuiServicos = await _context.Servico
                    .AnyAsync(s => s.ID_Veiculo != null && s.ID_Veiculo.ID_Veiculo == id);
                if (possuiServicos)
                {
                    return BadRequest("Não é possível excluir o veículo pois existem ordens de serviço vinculadas.");
                }

                _context.Veiculo.Remove(veiculo);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir veículo {Id}.", id);
                return BadRequest("Não foi possível excluir o veículo no momento.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarVeiculosParaSelect(string? q = null, int? clienteId = null)
        {
            try
            {
                var term = (q ?? "").ToLower().Trim();
                var query = _context.Veiculo
                    .Include(v => v.ID_Cliente)
                    .AsNoTracking()
                    .AsQueryable();

                if (clienteId.HasValue && clienteId.Value > 0)
                {
                    query = query.Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == clienteId.Value);
                }

                if (!string.IsNullOrEmpty(term))
                {
                    var termSemTraco = term.Replace("-", "");
                    query = query.Where(v =>
                        (v.Placa != null && (v.Placa.ToLower().Contains(term) || v.Placa.Replace("-", "").ToLower().Contains(termSemTraco))) ||
                        (v.Modelo != null && v.Modelo.ToLower().Contains(term)) ||
                        (v.Marca != null && v.Marca.ToLower().Contains(term)) ||
                        (v.ID_Cliente != null && v.ID_Cliente.Nome.ToLower().Contains(term)));
                }

                var veiculos = await query
                    .OrderBy(v => v.Modelo)
                    .Take(20)
                    .ToListAsync();

                var resultado = veiculos.Select(v => new 
                { 
                    id = v.ID_Veiculo, 
                    descricao = $"{v.Marca} {v.Modelo} - {v.Placa}".Trim(),
                    descricaoComCliente = $"{v.Marca} {v.Modelo} - {v.Placa} (Cliente: {v.ID_Cliente?.Nome ?? "N/A"})",
                    placa = v.Placa ?? "",
                    marca = v.Marca ?? "",
                    modelo = v.Modelo ?? "",
                    ano = v.Ano ?? "",
                    quilometragem = v.Quilometragem,
                    clienteId = v.ID_Cliente?.ID_Cliente,
                    clienteNome = v.ID_Cliente?.Nome ?? ""
                });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarVeiculosPorCliente(int clienteId, string? q = null)
        {
            try
            {
                var query = _context.Veiculo
                    .Include(v => v.ID_Cliente)
                    .AsNoTracking()
                    .Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == clienteId);

                if (!string.IsNullOrWhiteSpace(q))
                {
                    var term = q.ToLower().Trim();
                    var termSemTraco = term.Replace("-", "");
                    query = query.Where(v =>
                        (v.Placa != null && (v.Placa.ToLower().Contains(term) || v.Placa.Replace("-", "").ToLower().Contains(termSemTraco))) ||
                        (v.Modelo != null && v.Modelo.ToLower().Contains(term)) ||
                        (v.Marca != null && v.Marca.ToLower().Contains(term)));
                }

                var veiculos = await query
                    .OrderBy(v => v.Modelo)
                    .Select(v => new
                    {
                        id = v.ID_Veiculo,
                        descricao = $"{v.Marca} {v.Modelo} - {v.Placa}".Trim(),
                        placa = v.Placa ?? "",
                        marca = v.Marca ?? "",
                        modelo = v.Modelo ?? "",
                        ano = v.Ano ?? "",
                        quilometragem = v.Quilometragem,
                        clienteId = v.ID_Cliente != null ? (int?)v.ID_Cliente.ID_Cliente : null,
                        clienteNome = v.ID_Cliente != null ? v.ID_Cliente.Nome : ""
                    })
                    .ToListAsync();
                
                return Ok(veiculos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
