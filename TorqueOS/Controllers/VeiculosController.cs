using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS.Models;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.Entities;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize]
    [Controller]
    public class VeiculosController(DataContext context) : Controller
    {
        private readonly DataContext _context = context;

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ObterTabela(int pagina = 1, string? termoPesquisa = null)
        {
            try
            {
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
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Cadastrar(int? id_cliente = null)
        {
            ViewData["Title"] = "Veículos";
            ViewData["Subtitle"] = "Cadastrar Veículo";
            ViewData["ActionDestino"] = "/Veiculos/Cadastrar";
            
            var model = new VeiculoInsertViewModel();
            if (id_cliente.HasValue)
            {
                model.ID_Cliente = id_cliente.Value;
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
                    return BadRequest(ModelState);
                }

                var cliente = await _context.Cliente.FirstOrDefaultAsync(c => c.ID_Cliente == model.ID_Cliente);
                if (cliente == null)
                {
                    return BadRequest("Cliente não encontrado.");
                }

                var veiculo = new TorqueOS_Domain.Entities.Veiculos
                {
                    ID_Cliente = cliente,
                    Placa = model.Placa?.ToUpper().Trim(),
                    Marca = model.Marca?.Trim(),
                    Modelo = model.Modelo?.Trim(),
                    Ano = model.Ano?.Trim(),
                    Usuario = "admin"
                };

                _context.Veiculo.Add(veiculo);
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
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
        public async Task<IActionResult> ExcluirVeiculo(int id)
        {
            try
            {
                var veiculo = await _context.Veiculo.FindAsync(id);
                if (veiculo == null)
                {
                    return NotFound();
                }

                _context.Veiculo.Remove(veiculo);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarVeiculosParaSelect(string q)
        {
            try
            {
                var term = q.ToLower();
                var veiculos = await _context.Veiculo
                    .Include(v => v.ID_Cliente)
                    .Where(v => v.Placa.ToLower().Contains(term) || v.Modelo.ToLower().Contains(term) || v.Marca.ToLower().Contains(term))
                    .Take(20)
                    .ToListAsync();

                var resultado = veiculos.Select(v => new 
                { 
                    id = v.ID_Veiculo, 
                    descricao = $"{v.Marca} {v.Modelo} - {v.Placa} (Cliente: {v.ID_Cliente?.Nome ?? "N/A"})" 
                });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarVeiculosPorCliente(int clienteId)
        {
            try
            {
                var veiculos = await _context.Veiculo
                    .Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == clienteId)
                    .Select(v => new {
                        id = v.ID_Veiculo,
                        descricao = $"{v.Marca} {v.Modelo} - {v.Placa}"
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
