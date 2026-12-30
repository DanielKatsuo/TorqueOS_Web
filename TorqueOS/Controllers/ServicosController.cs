using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize(Policy = "Modulo:OrdensServico")]
    [Controller]
    public class ServicosController(
        DataContext context,
        IFinanceiroService financeiroService,
        IPecasService pecasService,
        IEmpresaService empresaService,
        ILogger<ServicosController> logger) : Controller
    {
        private readonly DataContext _context = context;
        private readonly IFinanceiroService _financeiroService = financeiroService;
        private readonly IPecasService _pecasService = pecasService;
        private readonly IEmpresaService _empresaService = empresaService;
        private readonly ILogger<ServicosController> _logger = logger;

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

                var servicoIds = itens.Select(s => s.ID_Servico).ToList();
                var totaisPorServico = await _context.ItemServico.AsNoTracking()
                    .Where(i => i.ID_Servico != null && servicoIds.Contains(i.ID_Servico.ID_Servico))
                    .GroupBy(i => i.ID_Servico!.ID_Servico)
                    .Select(g => new { ServicoId = g.Key, Total = g.Sum(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0)) })
                    .ToDictionaryAsync(x => x.ServicoId, x => x.Total);

                var servicosViewModels = itens.Select(s =>
                {
                    var valorItens = totaisPorServico.TryGetValue(s.ID_Servico, out var sub) ? sub : 0m;
                    var desconto = s.Desconto ?? 0m;
                    return new ServicoTabelaViewModel
                    {
                        ID_Servico = s.ID_Servico,
                        ClienteNome = s.ID_Cliente?.Nome ?? "N/A",
                        ClienteContato = s.ID_Cliente?.Contato ?? "",
                        VeiculoModelo = s.ID_Veiculo?.Modelo ?? "N/A",
                        VeiculoPlaca = s.ID_Veiculo?.Placa ?? "N/A",
                        Status = s.Status,
                        Dt_Entrada = s.Dt_Entrada,
                        Dt_Saida = s.Dt_Saida,
                        ValorTotal = Math.Max(0, valorItens - desconto),
                        Desconto = desconto,
                        Quilometragem = s.Quilometragem
                    };
                }).ToList();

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
                _logger.LogError(ex, "Erro ao carregar tabela de serviços.");
                return StatusCode(500, "Não foi possível carregar os serviços no momento.");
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
                    return BadRequest("Dados da ordem de serviço inválidos.");
                }

                if (!Enum.IsDefined(typeof(StatusServico), model.Status))
                {
                    return BadRequest("Status de serviço inválido.");
                }

                var desconto = model.Desconto ?? 0m;
                if (desconto < 0)
                {
                    return BadRequest("O desconto não pode ser negativo.");
                }

                if (model.Quilometragem.HasValue && model.Quilometragem.Value < 0)
                {
                    return BadRequest("A quilometragem não pode ser negativa.");
                }

                var (itensValidos, erroItens, itensDesserializados) = ValidarEDesserializarItens(model.ItensJson);
                if (!itensValidos)
                {
                    return BadRequest(erroItens);
                }

                var cliente = await _context.Cliente.FirstOrDefaultAsync(c => c.ID_Cliente == model.ID_Cliente);
                var veiculo = await _context.Veiculo.Include(v => v.ID_Cliente).FirstOrDefaultAsync(v => v.ID_Veiculo == model.ID_Veiculo);

                if (cliente == null || veiculo == null)
                {
                    return BadRequest("Cliente ou Veículo inválido.");
                }

                if (veiculo.ID_Cliente != null && veiculo.ID_Cliente.ID_Cliente != cliente.ID_Cliente)
                {
                    return BadRequest("O veículo selecionado não pertence ao cliente informado.");
                }

                var valorTotalItens = itensDesserializados.Sum(i => i.Quantidade * i.ValorUnitario);
                if (desconto > valorTotalItens && valorTotalItens > 0)
                {
                    return BadRequest("O desconto não pode ser maior que o valor total dos itens.");
                }

                var usuarioId = ObterUsuarioIdLogado();

                var strategy = _context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync();

                    var servico = new Servicos
                    {
                        ID_Cliente = cliente,
                        ID_Veiculo = veiculo,
                        Status = (StatusServico)model.Status,
                        Dt_Entrada = DateOnly.FromDateTime(model.Dt_Entrada),
                        Dt_Saida = model.Dt_Saida.HasValue ? DateOnly.FromDateTime(model.Dt_Saida.Value) : null,
                        Cod_Pedido = System.Security.Cryptography.RandomNumberGenerator.GetInt32(1000, 10000),
                        Quilometragem = model.Quilometragem,
                        DefeitoReclamado = model.DefeitoReclamado?.Trim(),
                        Diagnostico = model.Diagnostico?.Trim(),
                        Desconto = desconto
                    };

                    if (model.Quilometragem.HasValue && model.Quilometragem.Value > 0)
                    {
                        veiculo.Quilometragem = model.Quilometragem.Value;
                        _context.Veiculo.Update(veiculo);
                    }

                    _context.Servico.Add(servico);
                    await _context.SaveChangesAsync();

                    foreach (var item in itensDesserializados)
                    {
                        var totalItem = item.Quantidade * item.ValorUnitario;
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
                            await _pecasService.DebitarPecaPorServico(item.ID_Peca.Value, item.Quantidade, servico.ID_Servico, usuarioId);
                        }
                    }
                    await _context.SaveChangesAsync();

                    var valorTotalFinal = Math.Max(0, valorTotalItens - desconto);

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

                    await tx.CommitAsync();
                });

                return Ok();
            }
            catch (InvalidOperationException ex) when (EhErroDeNegocio(ex))
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar ordem de serviço.");
                return BadRequest("Não foi possível cadastrar a ordem de serviço no momento.");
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
                _logger.LogError(ex, "Erro ao visualizar serviço {Id}.", id);
                return BadRequest("Não foi possível carregar os detalhes da ordem de serviço no momento.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> VisualizarServico(int id)
        {
            return await Visualizar(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExcluirServico(int id)
        {
            try
            {
                var servico = await _context.Servico.FindAsync(id);
                if (servico == null)
                {
                    return NotFound();
                }

                var usuarioId = ObterUsuarioIdLogado();
                var strategy = _context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync();

                    await _financeiroService.RemoverLancamentoPorServico(id);

                    var itens = await _context.ItemServico.Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id).ToListAsync();
                    foreach (var item in itens)
                    {
                        if (item.ID_Peca.HasValue && item.ID_Peca.Value > 0 && (item.Quantidade ?? 0) > 0)
                        {
                            await _pecasService.EstornarPecaPorServico(item.ID_Peca.Value, item.Quantidade!.Value, id, usuarioId);
                        }
                    }
                    _context.ItemServico.RemoveRange(itens);

                    _context.Servico.Remove(servico);
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                });

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir serviço {Id}.", id);
                return BadRequest("Não foi possível excluir a ordem de serviço no momento.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AtualizarStatus(int id, int status)
        {
            try
            {
                if (!Enum.IsDefined(typeof(StatusServico), status))
                {
                    return BadRequest("Status de serviço inválido.");
                }

                var servico = await _context.Servico.Include(s => s.ID_Cliente).FirstOrDefaultAsync(s => s.ID_Servico == id);
                if (servico == null) return NotFound("Serviço não encontrado");

                var novoStatus = (StatusServico)status;
                servico.Status = novoStatus;
                
                if (novoStatus == StatusServico.Concluido && !servico.Dt_Saida.HasValue)
                {
                    servico.Dt_Saida = DateOnly.FromDateTime(DateTime.Now);
                }

                _context.Servico.Update(servico);
                await _context.SaveChangesAsync();

                var valorItens = await _context.ItemServico
                    .Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id)
                    .SumAsync(i => (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0));

                var valorTotal = Math.Max(0, valorItens - (servico.Desconto ?? 0m));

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
                _logger.LogError(ex, "Erro ao atualizar status do serviço {Id}.", id);
                return BadRequest("Não foi possível atualizar o status no momento.");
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
                _logger.LogError(ex, "Erro ao carregar edição do serviço {Id}.", id);
                return BadRequest("Não foi possível carregar os dados da ordem de serviço para edição.");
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
                if (!ModelState.IsValid)
                {
                    return BadRequest("Dados da ordem de serviço inválidos.");
                }

                var desconto = model.Desconto ?? 0m;
                if (desconto < 0)
                {
                    return BadRequest("O desconto não pode ser negativo.");
                }

                if (model.Quilometragem.HasValue && model.Quilometragem.Value < 0)
                {
                    return BadRequest("A quilometragem não pode ser negativa.");
                }

                // Valida e desserializa ItensJson ANTES de qualquer estorno/mutação no banco
                var (itensValidos, erroItens, itensDesserializados) = ValidarEDesserializarItens(model.ItensJson);
                if (!itensValidos)
                {
                    return BadRequest(erroItens);
                }

                var valorTotalNovo = itensDesserializados.Sum(i => i.Quantidade * i.ValorUnitario);
                if (desconto > valorTotalNovo && valorTotalNovo > 0)
                {
                    return BadRequest("O desconto não pode ser maior que o valor total dos itens.");
                }

                var servico = await _context.Servico
                    .Include(s => s.ID_Cliente)
                    .Include(s => s.ID_Veiculo)
                    .FirstOrDefaultAsync(s => s.ID_Servico == id);

                if (servico == null) return NotFound("Serviço não encontrado");

                var usuarioId = ObterUsuarioIdLogado();
                var strategy = _context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _context.Database.BeginTransactionAsync();

                    servico.Dt_Saida = model.Dt_Saida.HasValue ? DateOnly.FromDateTime(model.Dt_Saida.Value) : null;
                    servico.Quilometragem = model.Quilometragem;
                    servico.DefeitoReclamado = model.DefeitoReclamado?.Trim();
                    servico.Diagnostico = model.Diagnostico?.Trim();
                    servico.Desconto = desconto;

                    if (servico.ID_Veiculo != null && model.Quilometragem.HasValue && model.Quilometragem.Value > 0)
                    {
                        var veic = await _context.Veiculo.FirstOrDefaultAsync(v => v.ID_Veiculo == servico.ID_Veiculo.ID_Veiculo);
                        if (veic != null)
                        {
                            veic.Quilometragem = model.Quilometragem.Value;
                            _context.Veiculo.Update(veic);
                        }
                    }

                    var itensAntigos = await _context.ItemServico.Where(i => i.ID_Servico != null && i.ID_Servico.ID_Servico == id).ToListAsync();
                    foreach (var oldItem in itensAntigos)
                    {
                        if (oldItem.ID_Peca.HasValue && oldItem.ID_Peca.Value > 0 && (oldItem.Quantidade ?? 0) > 0)
                        {
                            await _pecasService.EstornarPecaPorServico(oldItem.ID_Peca.Value, oldItem.Quantidade!.Value, id, usuarioId);
                        }
                    }
                    _context.ItemServico.RemoveRange(itensAntigos);

                    foreach (var item in itensDesserializados)
                    {
                        var totalItem = item.Quantidade * item.ValorUnitario;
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
                            await _pecasService.DebitarPecaPorServico(item.ID_Peca.Value, item.Quantidade, id, usuarioId);
                        }
                    }

                    _context.Servico.Update(servico);
                    await _context.SaveChangesAsync();

                    var valorTotalNovoLiquido = Math.Max(0, valorTotalNovo - desconto);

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

                    await tx.CommitAsync();
                });

                return Ok();
            }
            catch (InvalidOperationException ex) when (EhErroDeNegocio(ex))
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar alteração do serviço {Id}.", id);
                return BadRequest("Não foi possível atualizar a ordem de serviço no momento.");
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
                ViewBag.Empresa = await _empresaService.ObterEmpresaAtualAsync();

                return View("../Servicos/GerarPdf", servico);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar PDF do serviço {Id}.", id);
                return BadRequest("Não foi possível gerar o documento da ordem de serviço.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarPecasEstoque(string? termo = null, string? categoria = null, int limite = 50)
        {
            try
            {
                limite = Math.Clamp(limite, 1, 100);
                var query = _context.Peca
                    .AsNoTracking()
                    .Where(p => p.Ativo);

                if (!string.IsNullOrWhiteSpace(categoria) && !categoria.Equals("Todas", StringComparison.OrdinalIgnoreCase))
                {
                    var cat = categoria.Trim().ToLower();
                    query = query.Where(p => p.Categoria != null && p.Categoria.ToLower() == cat);
                }

                if (!string.IsNullOrWhiteSpace(termo))
                {
                    var t = termo.Trim().ToLower();
                    query = query.Where(p =>
                        (p.Nome != null && p.Nome.ToLower().Contains(t)) ||
                        (p.CodigoSKU != null && p.CodigoSKU.ToLower().Contains(t)) ||
                        (p.Categoria != null && p.Categoria.ToLower().Contains(t)));
                }

                var pecas = await query
                    .OrderBy(p => p.Nome)
                    .Take(limite)
                    .Select(p => new
                    {
                        id = p.ID_Peca,
                        sku = p.CodigoSKU,
                        nome = p.Nome,
                        categoria = p.Categoria,
                        unidade = p.UnidadeMedida,
                        precoVenda = p.PrecoVenda,
                        precoCusto = p.PrecoCusto,
                        quantidadeAtual = p.QuantidadeAtual,
                        quantidadeMinima = p.QuantidadeMinima,
                        estaAbaixoDoMinimo = p.QuantidadeAtual <= p.QuantidadeMinima
                    })
                    .ToListAsync();

                return Json(pecas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar peças do estoque para a ordem de serviço.");
                return StatusCode(500, "Não foi possível carregar os produtos do estoque.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterCategoriasEstoque()
        {
            try
            {
                var cadastradas = await _context.CategoriaPeca
                    .AsNoTracking()
                    .Where(c => c.Ativo && !string.IsNullOrEmpty(c.Nome))
                    .Select(c => c.Nome)
                    .ToListAsync();

                var dasPecas = await _context.Peca
                    .AsNoTracking()
                    .Where(p => p.Ativo && !string.IsNullOrEmpty(p.Categoria))
                    .Select(p => p.Categoria)
                    .Distinct()
                    .ToListAsync();

                var categorias = cadastradas
                    .Concat(dasPecas)
                    .Select(c => c.Trim())
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                return Json(categorias);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter categorias de estoque para a ordem de serviço.");
                return StatusCode(500, "Não foi possível carregar as categorias.");
            }
        }

        private int? ObterUsuarioIdLogado()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) ? id : null;
        }

        private static (bool Valido, string? Erro, List<ServicoItemCadastroModel> Itens) ValidarEDesserializarItens(string? itensJson)
        {
            if (string.IsNullOrWhiteSpace(itensJson))
            {
                return (true, null, []);
            }

            List<ServicoItemCadastroModel>? itens;
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                itens = JsonSerializer.Deserialize<List<ServicoItemCadastroModel>>(itensJson, options);
            }
            catch (JsonException)
            {
                return (false, "Formato de itens (JSON) inválido.", []);
            }

            if (itens == null) return (true, null, []);
            if (itens.Count > 200) return (false, "Limite máximo de 200 itens por ordem de serviço excedido.", []);

            foreach (var item in itens)
            {
                if (item.Quantidade <= 0 || item.Quantidade > 999999)
                    return (false, "A quantidade de cada item deve ser maior que zero.", []);
                if (item.ValorUnitario < 0 || item.ValorUnitario > 99999999.99m)
                    return (false, "O valor unitário de cada item não pode ser negativo.", []);
                if (string.IsNullOrWhiteSpace(item.Descricao) || item.Descricao.Trim().Length > 250)
                    return (false, "Cada item deve possuir descrição válida (até 250 caracteres).", []);
            }

            return (true, null, itens);
        }

        private static bool EhErroDeNegocio(InvalidOperationException ex)
        {
            var ns = ex.TargetSite?.DeclaringType?.Namespace;
            return !string.IsNullOrEmpty(ns) && ns.StartsWith("TorqueOS", StringComparison.Ordinal);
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