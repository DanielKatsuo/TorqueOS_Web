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
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize]
    [Controller]
    public class ServicosController(DataContext context, IFinanceiroService financeiroService, IPecasService pecasService) : Controller
    {
        private readonly DataContext _context = context;
        private readonly IFinanceiroService _financeiroService = financeiroService;
        private readonly IPecasService _pecasService = pecasService;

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
                var itens = await query.OrderBy(s => (s.Status == StatusServico.Orcamento || s.Status == StatusServico.NaFila || s.Status == StatusServico.EmAndamento) ? 0 : 1)
                                      .ThenByDescending(s => s.ID_Servico)
                                      .Skip((pagina - 1) * tamanhoPagina)
                                      .Take(tamanhoPagina)
                                      .ToListAsync();

                var servicosViewModels = new List<ServicoTabelaViewModel>();
                foreach (var s in itens)
                {
                    var valorItens = await _context.ItemServico
                        .Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == s.ID_Servico)
                        .SumAsync(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));

                    var desconto = s.Desconto ?? 0m;
                    var valorTotalLiquido = Math.Max(0, valorItens - desconto);

                    servicosViewModels.Add(new ServicoTabelaViewModel
                    {
                        ID_Servico = s.ID_Servico,
                        ClienteNome = s.ID_Cliente?.Nome ?? "N/A",
                        ClienteContato = s.ID_Cliente?.Contato ?? "",
                        VeiculoModelo = s.ID_Veiculo?.Modelo ?? "N/A",
                        VeiculoPlaca = s.ID_Veiculo?.Placa ?? "N/A",
                        Status = s.Status,
                        Dt_Entrada = s.Dt_Entrada,
                        Dt_Saida = s.Dt_Saida,
                        ValorTotal = valorTotalLiquido,
                        Desconto = desconto,
                        Quilometragem = s.Quilometragem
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
        public async Task<IActionResult> Cadastrar(int? clienteId = null, int? veiculoId = null)
        {
            ViewBag.Clientes = await _context.Cliente.OrderBy(c => c.Nome).ToListAsync();
            ViewBag.Veiculos = await _context.Veiculo.Include(v => v.ID_Cliente).OrderBy(v => v.Modelo).ToListAsync();

            if (veiculoId.HasValue && veiculoId.Value > 0)
            {
                var veiculo = await _context.Veiculo
                    .Include(v => v.ID_Cliente)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(v => v.ID_Veiculo == veiculoId.Value);

                if (veiculo != null)
                {
                    ViewBag.VeiculoPreSelecionadoId = veiculo.ID_Veiculo;
                    ViewBag.VeiculoPreSelecionadoDesc = $"{veiculo.Marca} {veiculo.Modelo} - {veiculo.Placa}".Trim();
                    ViewBag.VeiculoQuilometragem = veiculo.Quilometragem;

                    if (veiculo.ID_Cliente != null)
                    {
                        ViewBag.ClientePreSelecionadoId = veiculo.ID_Cliente.ID_Cliente;
                        ViewBag.ClientePreSelecionadoNome = veiculo.ID_Cliente.Nome;
                    }
                }
            }
            else if (clienteId.HasValue && clienteId.Value > 0)
            {
                var cliente = await _context.Cliente
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.ID_Cliente == clienteId.Value);

                if (cliente != null)
                {
                    ViewBag.ClientePreSelecionadoId = cliente.ID_Cliente;
                    ViewBag.ClientePreSelecionadoNome = cliente.Nome;

                    var veiculosDoCliente = await _context.Veiculo
                        .AsNoTracking()
                        .Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == cliente.ID_Cliente)
                        .ToListAsync();

                    if (veiculosDoCliente.Count == 1)
                    {
                        var v = veiculosDoCliente[0];
                        ViewBag.VeiculoPreSelecionadoId = v.ID_Veiculo;
                        ViewBag.VeiculoPreSelecionadoDesc = $"{v.Marca} {v.Modelo} - {v.Placa}".Trim();
                        ViewBag.VeiculoQuilometragem = v.Quilometragem;
                    }
                }
            }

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
                    Cod_Pedido = new Random().Next(1000, 9999),
                    Quilometragem = model.Quilometragem,
                    DefeitoReclamado = model.DefeitoReclamado?.Trim(),
                    Diagnostico = model.Diagnostico?.Trim(),
                    Desconto = model.Desconto ?? 0m
                };

                // Atualiza KM no veículo se informado
                if (model.Quilometragem.HasValue && model.Quilometragem.Value > 0)
                {
                    veiculo.Quilometragem = model.Quilometragem.Value;
                    _context.Veiculo.Update(veiculo);
                }

                _context.Servico.Add(servico);
                await _context.SaveChangesAsync();

                decimal valorTotalItens = 0;
                // Salvar Itens se houver
                if (!string.IsNullOrEmpty(model.ItensJson))
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var itens = JsonSerializer.Deserialize<List<ServicoItemCadastroModel>>(model.ItensJson, options);
                    
                    if (itens != null)
                    {
                        foreach (var item in itens)
                        {
                            var totalItem = item.Quantidade * item.ValorUnitario;
                            valorTotalItens += totalItem;

                            var itemEntity = new ItensServico
                            {
                                ID_Servico = servico,
                                Tipo = item.Tipo?.Trim(),
                                Descricao = item.Descricao?.Trim(),
                                Quantidade = item.Quantidade,
                                Valor_Unitario = item.ValorUnitario,
                                Valor_Total = totalItem,
                                DT_Item = servico.Dt_Entrada,
                                ID_Peca = item.ID_Peca
                            };
                            _context.ItemServico.Add(itemEntity);

                            if (item.ID_Peca.HasValue && item.ID_Peca.Value > 0)
                            {
                                await _pecasService.DebitarPecaPorServico(item.ID_Peca.Value, item.Quantidade, servico.ID_Servico);
                            }
                        }
                        await _context.SaveChangesAsync();
                    }
                }

                var valorTotalFinal = Math.Max(0, valorTotalItens - (servico.Desconto ?? 0m));

                // Sincroniza com o Financeiro se já cadastrado como Concluído
                if (servico.Status == StatusServico.Concluido && valorTotalFinal > 0)
                {
                    await _financeiroService.SincronizarStatusServicoFinanceiro(
                        servico.ID_Servico,
                        StatusServico.Concluido,
                        valorTotalFinal,
                        servico.Dt_Saida,
                        cliente.ID_Cliente
                    );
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

                var subtotal = itens.Sum(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));
                var desconto = servico.Desconto ?? 0m;
                var valorTotal = Math.Max(0, subtotal - desconto);

                ViewBag.Itens = itens;
                ViewBag.Subtotal = subtotal;
                ViewBag.Desconto = desconto;
                ViewBag.ValorTotal = valorTotal;

                return View("../Servicos/Visualizar", servico);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> VisualizarServico(int id)
        {
            return await Visualizar(id);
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

                // Remove vínculo financeiro
                await _financeiroService.RemoverLancamentoPorServico(id);

                // Remove os itens associados primeiro e estorna o estoque das peças vinculadas
                var itens = await _context.ItemServico.Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id).ToListAsync();
                foreach (var item in itens)
                {
                    if (item.ID_Peca.HasValue && item.ID_Peca.Value > 0 && (item.Quantidade ?? 0) > 0)
                    {
                        await _pecasService.EstornarPecaPorServico(item.ID_Peca.Value, item.Quantidade!.Value, id);
                    }
                }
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
                var servico = await _context.Servico.Include(s => s.ID_Cliente).FirstOrDefaultAsync(s => s.ID_Servico == id);
                if (servico == null) return NotFound("Serviço não encontrado");

                var novoStatus = (StatusServico)status;
                servico.Status = novoStatus;
                
                // Se mudou para Concluído, preenche a data de saída se estiver vazia
                if (novoStatus == StatusServico.Concluido && !servico.Dt_Saida.HasValue)
                {
                    servico.Dt_Saida = DateOnly.FromDateTime(DateTime.Now);
                }

                _context.Servico.Update(servico);
                await _context.SaveChangesAsync();

                // Recalcula o valor total dos itens do serviço considerando desconto
                var valorItens = await _context.ItemServico
                    .Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id)
                    .SumAsync(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));

                var valorTotal = Math.Max(0, valorItens - (servico.Desconto ?? 0m));

                // Sincronização Bidirecional com o Financeiro
                await _financeiroService.SincronizarStatusServicoFinanceiro(
                    id,
                    novoStatus,
                    valorTotal,
                    servico.Dt_Saida,
                    servico.ID_Cliente?.ID_Cliente
                );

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

                var subtotal = itens.Sum(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));
                var desconto = servico.Desconto ?? 0m;
                var valorTotal = Math.Max(0, subtotal - desconto);

                ViewBag.Subtotal = subtotal;
                ViewBag.Desconto = desconto;
                ViewBag.ValorTotal = valorTotal;
                
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                ViewBag.ItensJson = JsonSerializer.Serialize(itens.Select(i => new ServicoItemCadastroModel
                {
                    Tipo = i.Tipo,
                    Descricao = i.Descricao,
                    Quantidade = i.Quantidade ?? 1,
                    ValorUnitario = i.Valor_Unitario ?? 0,
                    ID_Peca = i.ID_Peca
                }), jsonOptions);

                var model = new ServicoCadastroViewModel
                {
                    ID_Cliente = servico.ID_Cliente?.ID_Cliente ?? 0,
                    ID_Veiculo = servico.ID_Veiculo?.ID_Veiculo ?? 0,
                    Status = (int)(servico.Status ?? StatusServico.NaFila),
                    Dt_Entrada = servico.Dt_Entrada.ToDateTime(TimeOnly.MinValue),
                    Dt_Saida = servico.Dt_Saida?.ToDateTime(TimeOnly.MinValue),
                    ItensJson = ViewBag.ItensJson,
                    Quilometragem = servico.Quilometragem,
                    DefeitoReclamado = servico.DefeitoReclamado,
                    Diagnostico = servico.Diagnostico,
                    Desconto = servico.Desconto ?? 0m
                };

                ViewData["ID_Servico"] = servico.ID_Servico;
                return View("../Servicos/Editar", model);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            return await EditarServico(id);
        }

        [HttpPost]
        public async Task<IActionResult> SalvarAlteracaoServico(int id, ServicoCadastroViewModel model)
        {
            try
            {
                var servico = await _context.Servico
                    .Include(s => s.ID_Cliente)
                    .Include(s => s.ID_Veiculo)
                    .FirstOrDefaultAsync(s => s.ID_Servico == id);

                if (servico == null) return NotFound("Serviço não encontrado");

                // Atualizar dados operacionais e financeiros permitidos
                servico.Dt_Saida = model.Dt_Saida.HasValue ? DateOnly.FromDateTime(model.Dt_Saida.Value) : null;
                servico.Quilometragem = model.Quilometragem;
                servico.DefeitoReclamado = model.DefeitoReclamado?.Trim();
                servico.Diagnostico = model.Diagnostico?.Trim();
                servico.Desconto = model.Desconto ?? 0m;

                if (servico.ID_Veiculo != null && model.Quilometragem.HasValue && model.Quilometragem.Value > 0)
                {
                    var veic = await _context.Veiculo.FirstOrDefaultAsync(v => v.ID_Veiculo == servico.ID_Veiculo.ID_Veiculo);
                    if (veic != null)
                    {
                        veic.Quilometragem = model.Quilometragem.Value;
                        _context.Veiculo.Update(veic);
                    }
                }

                // Estorna itens antigos vinculados ao estoque
                var itensAntigos = await _context.ItemServico.Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id).ToListAsync();
                foreach (var oldItem in itensAntigos)
                {
                    if (oldItem.ID_Peca.HasValue && oldItem.ID_Peca.Value > 0 && (oldItem.Quantidade ?? 0) > 0)
                    {
                        await _pecasService.EstornarPecaPorServico(oldItem.ID_Peca.Value, oldItem.Quantidade!.Value, id);
                    }
                }
                _context.ItemServico.RemoveRange(itensAntigos);

                decimal valorTotalNovo = 0;
                if (!string.IsNullOrEmpty(model.ItensJson))
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var itens = JsonSerializer.Deserialize<List<ServicoItemCadastroModel>>(model.ItensJson, options);
                    
                    if (itens != null)
                    {
                        foreach (var item in itens)
                        {
                            var totalItem = item.Quantidade * item.ValorUnitario;
                            valorTotalNovo += totalItem;

                            var itemEntity = new ItensServico
                            {
                                ID_Servico = servico,
                                Tipo = item.Tipo?.Trim(),
                                Descricao = item.Descricao?.Trim(),
                                Quantidade = item.Quantidade,
                                Valor_Unitario = item.ValorUnitario,
                                Valor_Total = totalItem,
                                DT_Item = servico.Dt_Entrada,
                                ID_Peca = item.ID_Peca
                            };
                            _context.ItemServico.Add(itemEntity);

                            if (item.ID_Peca.HasValue && item.ID_Peca.Value > 0)
                            {
                                await _pecasService.DebitarPecaPorServico(item.ID_Peca.Value, item.Quantidade, id);
                            }
                        }
                    }
                }

                _context.Servico.Update(servico);
                await _context.SaveChangesAsync();

                var valorTotalNovoLiquido = Math.Max(0, valorTotalNovo - (servico.Desconto ?? 0m));

                // Sincroniza valores atualizados com o Financeiro
                if (servico.Status == StatusServico.Concluido)
                {
                    await _financeiroService.SincronizarStatusServicoFinanceiro(
                        id,
                        StatusServico.Concluido,
                        valorTotalNovoLiquido,
                        servico.Dt_Saida,
                        servico.ID_Cliente?.ID_Cliente
                    );
                }
                else
                {
                    await _financeiroService.SincronizarValorServicoFinanceiro(id, valorTotalNovoLiquido);
                }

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

                var subtotal = itens.Sum(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));
                var desconto = servico.Desconto ?? 0m;
                var valorTotal = Math.Max(0, subtotal - desconto);

                ViewBag.Itens = itens;
                ViewBag.Subtotal = subtotal;
                ViewBag.Desconto = desconto;
                ViewBag.ValorTotal = valorTotal;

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
        public string ClienteContato { get; set; } = "";
        public string VeiculoModelo { get; set; } = "";
        public string VeiculoPlaca { get; set; } = "";
        public StatusServico? Status { get; set; }
        public DateOnly Dt_Entrada { get; set; }
        public DateOnly? Dt_Saida { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal? Desconto { get; set; }
        public int? Quilometragem { get; set; }
    }

    public class ServicoCadastroViewModel
    {
        public int ID_Cliente { get; set; }
        public int ID_Veiculo { get; set; }
        public int Status { get; set; }
        public DateTime Dt_Entrada { get; set; }
        public DateTime? Dt_Saida { get; set; }
        public string? ItensJson { get; set; }
        public int? Quilometragem { get; set; }
        public string? DefeitoReclamado { get; set; }
        public string? Diagnostico { get; set; }
        public decimal? Desconto { get; set; }
    }

    public class ServicoItemCadastroModel
    {
        public string? Tipo { get; set; }
        public string? Descricao { get; set; }
        public decimal Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public int? ID_Peca { get; set; }
    }
}