using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.Entities;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize]
    [Controller]
    public class ServicosController(DataContext context) : Controller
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
                var query = _context.Servico.Include(s => s.ID_Cliente).Include(s => s.ID_Veiculo).AsNoTracking();

                if (!string.IsNullOrEmpty(termoPesquisa))
                {
                    var term = termoPesquisa.ToLower();
                    query = query.Where(s => (s.ID_Cliente != null && s.ID_Cliente.Nome.ToLower().Contains(term)) || 
                                             (s.ID_Veiculo != null && (s.ID_Veiculo.Placa.ToLower().Contains(term) || s.ID_Veiculo.Modelo.ToLower().Contains(term))));
                }

                var totalServicos = await query.CountAsync();
                var itens = await query.OrderBy(s => s.Status == StatusServico.NaFila ? 0 : 1)
                                      .ThenByDescending(s => s.ID_Servico)
                                      .Skip((pagina - 1) * tamanhoPagina)
                                      .Take(tamanhoPagina)
                                      .ToListAsync();

                var servicosViewModels = new List<ServicoTabelaViewModel>();
                foreach (var s in itens)
                {
                    var valorTotal = await _context.ItemServico
                        .Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == s.ID_Servico)
                        .SumAsync(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));

                    servicosViewModels.Add(new ServicoTabelaViewModel
                    {
                        ID_Servico = s.ID_Servico,
                        ClienteNome = s.ID_Cliente?.Nome ?? "N/A",
                        VeiculoModelo = s.ID_Veiculo?.Modelo ?? "N/A",
                        VeiculoPlaca = s.ID_Veiculo?.Placa ?? "N/A",
                        Status = s.Status,
                        Dt_Entrada = s.Dt_Entrada,
                        Dt_Saida = s.Dt_Saida,
                        ValorTotal = valorTotal
                    });
                }

                var viewModel = new PaginacaoTabela<ServicoTabelaViewModel>
                {
                    Itens = servicosViewModels,
                    PaginaAtual = pagina,
                    TotalPaginas = (int)Math.Ceiling(totalServicos / (double)tamanhoPagina)
                };

                return PartialView("../Servicos/Partials/_PartialTabela", viewModel);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Cadastrar()
        {
            ViewBag.Clientes = await _context.Cliente.OrderBy(c => c.Nome).ToListAsync();
            ViewBag.Veiculos = await _context.Veiculo.Include(v => v.ID_Cliente).OrderBy(v => v.Modelo).ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(ServicoCadastroViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var cliente = await _context.Cliente.FirstOrDefaultAsync(c => c.ID_Cliente == model.ID_Cliente);
                var veiculo = await _context.Veiculo.FirstOrDefaultAsync(v => v.ID_Veiculo == model.ID_Veiculo);

                if (cliente == null || veiculo == null)
                {
                    return BadRequest("Cliente ou Veículo inválido.");
                }

                var servico = new Servicos
                {
                    ID_Cliente = cliente,
                    ID_Veiculo = veiculo,
                    Status = (StatusServico)model.Status,
                    Dt_Entrada = DateOnly.FromDateTime(model.Dt_Entrada),
                    Dt_Saida = model.Dt_Saida.HasValue ? DateOnly.FromDateTime(model.Dt_Saida.Value) : null,
                    Cod_Pedido = new Random().Next(1000, 9999) // Gera código aleatório
                };

                _context.Servico.Add(servico);
                await _context.SaveChangesAsync();

                // Salvar Itens se houver
                if (!string.IsNullOrEmpty(model.ItensJson))
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var itens = JsonSerializer.Deserialize<List<ServicoItemCadastroModel>>(model.ItensJson, options);
                    
                    if (itens != null)
                    {
                        foreach (var item in itens)
                        {
                            var itemEntity = new ItensServico
                            {
                                ID_Servico = servico,
                                Tipo = item.Tipo?.Trim(),
                                Descricao = item.Descricao?.Trim(),
                                Quantidade = item.Quantidade,
                                Valor_Unitario = item.ValorUnitario,
                                Valor_Total = item.Quantidade * item.ValorUnitario,
                                DT_Item = servico.Dt_Entrada
                            };
                            _context.ItemServico.Add(itemEntity);
                        }
                        await _context.SaveChangesAsync();
                    }
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Visualizar(int id)
        {
            try
            {
                var servico = await _context.Servico
                    .Include(s => s.ID_Cliente)
                    .Include(s => s.ID_Veiculo)
                    .FirstOrDefaultAsync(s => s.ID_Servico == id);

                if (servico == null)
                {
                    return NotFound();
                }

                var itens = await _context.ItemServico
                    .Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id)
                    .ToListAsync();

                ViewBag.Itens = itens;
                ViewBag.ValorTotal = itens.Sum(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));

                return View("../Servicos/Visualizar", servico);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExcluirServico(int id)
        {
            try
            {
                var servico = await _context.Servico.FindAsync(id);
                if (servico == null)
                {
                    return NotFound();
                }

                // Remove os itens associados primeiro
                var itens = await _context.ItemServico.Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id).ToListAsync();
                _context.ItemServico.RemoveRange(itens);

                _context.Servico.Remove(servico);
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AtualizarStatus(int id, int status)
        {
            try
            {
                var servico = await _context.Servico.FindAsync(id);
                if (servico == null) return NotFound("Serviço não encontrado");

                servico.Status = (StatusServico)status;
                
                // Se mudou para Concluído, preenche a data de saída se estiver vazia
                if (servico.Status == StatusServico.Concluido && !servico.Dt_Saida.HasValue)
                {
                    servico.Dt_Saida = DateOnly.FromDateTime(DateTime.Now);
                }

                _context.Servico.Update(servico);
                await _context.SaveChangesAsync();

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditarServico(int id)
        {
            try
            {
                var servico = await _context.Servico
                    .Include(s => s.ID_Cliente)
                    .Include(s => s.ID_Veiculo)
                    .FirstOrDefaultAsync(s => s.ID_Servico == id);

                if (servico == null) return NotFound();

                ViewBag.Clientes = await _context.Cliente.OrderBy(c => c.Nome).ToListAsync();
                ViewBag.Veiculos = await _context.Veiculo.Include(v => v.ID_Cliente).OrderBy(v => v.Modelo).ToListAsync();
                
                var itens = await _context.ItemServico
                    .Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id)
                    .ToListAsync();
                
                ViewBag.ItensJson = JsonSerializer.Serialize(itens.Select(i => new ServicoItemCadastroModel
                {
                    Tipo = i.Tipo,
                    Descricao = i.Descricao,
                    Quantidade = i.Quantidade ?? 1,
                    ValorUnitario = i.Valor_Unitario ?? 0
                }));

                var model = new ServicoCadastroViewModel
                {
                    ID_Cliente = servico.ID_Cliente?.ID_Cliente ?? 0,
                    ID_Veiculo = servico.ID_Veiculo?.ID_Veiculo ?? 0,
                    Status = (int)servico.Status,
                    Dt_Entrada = servico.Dt_Entrada.ToDateTime(TimeOnly.MinValue),
                    Dt_Saida = servico.Dt_Saida?.ToDateTime(TimeOnly.MinValue),
                    ItensJson = ViewBag.ItensJson
                };

                ViewData["ID_Servico"] = servico.ID_Servico;
                return View("../Servicos/Editar", model);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SalvarAlteracaoServico(int id, ServicoCadastroViewModel model)
        {
            try
            {
                var servico = await _context.Servico.FirstOrDefaultAsync(s => s.ID_Servico == id);
                if (servico == null) return NotFound("Serviço não encontrado");

                // Atualizar dados permitidos
                servico.Dt_Saida = model.Dt_Saida.HasValue ? DateOnly.FromDateTime(model.Dt_Saida.Value) : null;
                // Status, Dt_Entrada, ID_Cliente, ID_Veiculo são bloqueados de alteração, então não os atualizamos aqui.

                // Atualizar Itens
                var itensAntigos = await _context.ItemServico.Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id).ToListAsync();
                _context.ItemServico.RemoveRange(itensAntigos);

                if (!string.IsNullOrEmpty(model.ItensJson))
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var itens = JsonSerializer.Deserialize<List<ServicoItemCadastroModel>>(model.ItensJson, options);
                    
                    if (itens != null)
                    {
                        foreach (var item in itens)
                        {
                            var itemEntity = new ItensServico
                            {
                                ID_Servico = servico,
                                Tipo = item.Tipo?.Trim(),
                                Descricao = item.Descricao?.Trim(),
                                Quantidade = item.Quantidade,
                                Valor_Unitario = item.ValorUnitario,
                                Valor_Total = item.Quantidade * item.ValorUnitario,
                                DT_Item = servico.Dt_Entrada
                            };
                            _context.ItemServico.Add(itemEntity);
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GerarPdf(int id)
        {
            try
            {
                var servico = await _context.Servico
                    .Include(s => s.ID_Cliente)
                    .Include(s => s.ID_Veiculo)
                    .FirstOrDefaultAsync(s => s.ID_Servico == id);

                if (servico == null) return NotFound();

                var itens = await _context.ItemServico
                    .Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id)
                    .ToListAsync();

                ViewBag.Itens = itens;
                ViewBag.ValorTotal = itens.Sum(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));

                return View("../Servicos/GerarPdf", servico);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class ServicoTabelaViewModel
    {
        public int ID_Servico { get; set; }
        public string ClienteNome { get; set; } = "";
        public string VeiculoModelo { get; set; } = "";
        public string VeiculoPlaca { get; set; } = "";
        public StatusServico? Status { get; set; }
        public DateOnly Dt_Entrada { get; set; }
        public DateOnly? Dt_Saida { get; set; }
        public decimal ValorTotal { get; set; }
    }

    public class ServicoCadastroViewModel
    {
        public int ID_Cliente { get; set; }
        public int ID_Veiculo { get; set; }
        public int Status { get; set; }
        public DateTime Dt_Entrada { get; set; }
        public DateTime? Dt_Saida { get; set; }
        public string? ItensJson { get; set; }
    }

    public class ServicoItemCadastroModel
    {
        public string? Tipo { get; set; }
        public string? Descricao { get; set; }
        public decimal Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
    }
}
