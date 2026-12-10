using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS.Models;
using TorqueOS_Domain.Entities;
using TorqueOS_Infra.Data;
using StatusServico = TorqueOS_Domain.Entities.StatusServico;

namespace TorqueOS.Controllers
{
    [Authorize]
    [Controller]
    public class HomeController(DataContext context, ILogger<HomeController> logger) : Controller
    {
        private readonly DataContext _context = context;
        private readonly ILogger<HomeController> _logger = logger;

        [Authorize(Policy = "Modulo:Dashboard")]
        public async Task<IActionResult> Index()
        {
            var hoje = DateTime.Today;
            var inicioMes = new DateOnly(hoje.Year, hoje.Month, 1);
            var fimMes = inicioMes.AddMonths(1).AddDays(-1);

            // 1. Contadores Básicos
            var totalClientes = await _context.Cliente.CountAsync();
            var totalVeiculos = await _context.Veiculo.CountAsync();
            var totalServicos = await _context.Servico.CountAsync();
            
            // 2. Fluxo Operacional (Funil da Oficina)
            var servicosNaFila = await _context.Servico.CountAsync(s => s.Status == StatusServico.NaFila);
            var servicosEmAndamento = await _context.Servico.CountAsync(s => s.Status == StatusServico.EmAndamento);
            var servicosConcluidosMes = await _context.Servico.CountAsync(s => s.Status == StatusServico.Concluido && s.Dt_Saida >= inicioMes && s.Dt_Saida <= fimMes);

            // 3. Indicadores Financeiros do Mês
            var lancamentosMes = await _context.LancamentoFinanceiro
                .Where(l => l.DataVencimento >= inicioMes && l.DataVencimento <= fimMes)
                .ToListAsync();

            var faturamentoMes = lancamentosMes.Where(l => l.Tipo == TipoLancamento.Receita && l.Status == StatusLancamento.Pago).Sum(l => l.Valor);
            var totalAReceberMes = lancamentosMes.Where(l => l.Tipo == TipoLancamento.Receita).Sum(l => l.Valor);
            var contasAPagarMes = lancamentosMes.Where(l => l.Tipo == TipoLancamento.Despesa && l.Status != StatusLancamento.Pago).Sum(l => l.Valor);
            var totalDespesasPagas = lancamentosMes.Where(l => l.Tipo == TipoLancamento.Despesa && l.Status == StatusLancamento.Pago).Sum(l => l.Valor);
            
            var ticketMedio = servicosConcluidosMes > 0 ? faturamentoMes / servicosConcluidosMes : (totalServicos > 0 && faturamentoMes > 0 ? faturamentoMes / totalServicos : 0);

            ViewBag.TotalClientes = totalClientes;
            ViewBag.TotalVeiculos = totalVeiculos;
            ViewBag.TotalServicos = totalServicos;
            
            ViewBag.ServicosNaFila = servicosNaFila;
            ViewBag.ServicosEmAndamento = servicosEmAndamento;
            ViewBag.ServicosConcluidosMes = servicosConcluidosMes;

            ViewBag.FaturamentoMes = faturamentoMes;
            ViewBag.TotalAReceberMes = totalAReceberMes;
            ViewBag.ContasAPagarMes = contasAPagarMes;
            ViewBag.SaldoMes = faturamentoMes - totalDespesasPagas;
            ViewBag.TicketMedio = ticketMedio;

            // 4. Serviços Ativos / Prioritários no Pátio
            var servicosAtivosRaw = await _context.Servico
                .Include(s => s.ID_Cliente)
                .Include(s => s.ID_Veiculo)
                .Where(s => s.Status == StatusServico.Orcamento || s.Status == StatusServico.NaFila || s.Status == StatusServico.EmAndamento)
                .OrderBy(s => s.Status == StatusServico.EmAndamento ? 0 : (s.Status == StatusServico.NaFila ? 1 : 2))
                .ThenBy(s => s.Dt_Entrada)
                .Take(5)
                .ToListAsync();

            var idsAtivos = servicosAtivosRaw.Select(s => s.ID_Servico).ToList();
            var itensAtivos = await _context.ItemServico
                .Where(i => i.ID_Servico != null && idsAtivos.Contains(i.ID_Servico.ID_Servico))
                .Select(i => new { ServicoId = i.ID_Servico!.ID_Servico, Subtotal = (i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0) })
                .ToListAsync();

            var totaisPorServico = itensAtivos
                .GroupBy(i => i.ServicoId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Subtotal));

            var servicosAtivos = servicosAtivosRaw.Select(s => new ServicoAtivoViewModel
            {
                ID_Servico = s.ID_Servico,
                ClienteNome = s.ID_Cliente != null ? s.ID_Cliente.Nome : "Cliente Não Informado",
                VeiculoDescricao = s.ID_Veiculo != null ? $"{s.ID_Veiculo.Marca} {s.ID_Veiculo.Modelo}" : "Veículo",
                Placa = s.ID_Veiculo != null ? s.ID_Veiculo.Placa : "",
                Status = s.Status ?? StatusServico.NaFila,
                Dt_Entrada = s.Dt_Entrada.ToString("dd/MM/yyyy"),
                ValorTotal = Math.Max(0, (totaisPorServico.TryGetValue(s.ID_Servico, out var sub) ? sub : 0m) - (s.Desconto ?? 0m))
            }).ToList();

            ViewBag.ServicosAtivos = servicosAtivos;

            // 5. Receita por Categoria (Mão de Obra vs Peças) agregada no SQL
            var receitaPecas = await _context.ItemServico.AsNoTracking()
                .Where(i => i.ID_Peca.HasValue || (i.Tipo != null && i.Tipo.ToLower().Contains("peça")))
                .SumAsync(i => (decimal?)((i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0))) ?? 0m;

            var receitaServicos = await _context.ItemServico.AsNoTracking()
                .Where(i => !i.ID_Peca.HasValue && (i.Tipo == null || !i.Tipo.ToLower().Contains("peça")))
                .SumAsync(i => (decimal?)((i.Quantidade ?? 0) * (i.Valor_Unitario ?? 0))) ?? 0m;

            ViewBag.ReceitaServicos = receitaServicos;
            ViewBag.ReceitaPecas = receitaPecas;

            var pecasBaixas = await _context.Peca
                .Where(p => p.Ativo && p.QuantidadeAtual <= p.QuantidadeMinima)
                .OrderBy(p => p.QuantidadeAtual)
                .Select(p => p.Nome)
                .ToListAsync();

            ViewBag.QtdPecasBaixas = pecasBaixas.Count;
            ViewBag.ResumoPecasBaixas = pecasBaixas.Any() ? string.Join(" • ", pecasBaixas.Take(2)) : "";

            // 5b. Serviços por categoria
            var servicosPorCategoria = await _context.ItemServico
                .GroupBy(i => i.Tipo)
                .Select(g => new CategoriaServicoViewModel { Categoria = g.Key ?? "Outros", Quantidade = g.Count() })
                .OrderByDescending(x => x.Quantidade)
                .Take(4)
                .ToListAsync();

            if (servicosPorCategoria.Count == 0)
            {
                servicosPorCategoria.Add(new CategoriaServicoViewModel { Categoria = "Manutenção Geral", Quantidade = 0 });
                servicosPorCategoria.Add(new CategoriaServicoViewModel { Categoria = "Troca de Óleo", Quantidade = 0 });
                servicosPorCategoria.Add(new CategoriaServicoViewModel { Categoria = "Revisão Elétrica", Quantidade = 0 });
            }
            
            ViewBag.ServicosPorCategoria = servicosPorCategoria;

            // 6. Últimos Cadastros
            var ultimosClientes = await _context.Cliente
                .OrderByDescending(c => c.ID_Cliente)
                .Take(3)
                .Select(c => new UltimoCadastroViewModel
                {
                    Tipo = "Cliente",
                    NomeDescricao = c.Nome,
                    Data = c.DT_Cadastro.ToString("dd/MM/yyyy"),
                    Link = $"/Clientes/Visualizar/{c.ID_Cliente}"
                })
                .ToListAsync();

            var ultimosVeiculos = await _context.Veiculo
                .OrderByDescending(v => v.ID_Veiculo)
                .Take(3)
                .Select(v => new UltimoCadastroViewModel
                {
                    Tipo = "Veículo",
                    NomeDescricao = $"{v.Marca} {v.Modelo} - {v.Placa}",
                    Data = "Recente",
                    Link = $"/Veiculos/EditarVeiculo?id={v.ID_Veiculo}"
                })
                .ToListAsync();

            var ultimosCadastros = ultimosClientes.Concat(ultimosVeiculos).Take(6).ToList();
            ViewBag.UltimosCadastros = ultimosCadastros;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> BuscaGlobal(string? q)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 1)
                {
                    return Ok(new { clientes = Array.Empty<object>(), veiculos = Array.Empty<object>(), servicos = Array.Empty<object>() });
                }

                var term = q.Trim().ToLower();
                var termSemTraco = term.Replace("-", "").Replace("#", "");

                // 1. Clientes (nome ou contato)
                var clientes = await _context.Cliente
                    .AsNoTracking()
                    .Where(c => c.Nome.ToLower().Contains(term) ||
                                (c.Contato != null && c.Contato.ToLower().Contains(termSemTraco)))
                    .Take(5)
                    .Select(c => new
                    {
                        id = c.ID_Cliente,
                        nome = c.Nome,
                        contato = c.Contato ?? "",
                        link = $"/Clientes/Visualizar?id={c.ID_Cliente}"
                    })
                    .ToListAsync();

                // 2. Veículos (placa, modelo, marca)
                var veiculos = await _context.Veiculo
                    .Include(v => v.ID_Cliente)
                    .AsNoTracking()
                    .Where(v => (v.Placa != null && (v.Placa.ToLower().Contains(term) || v.Placa.Replace("-", "").ToLower().Contains(termSemTraco))) ||
                                (v.Modelo != null && v.Modelo.ToLower().Contains(term)) ||
                                (v.Marca != null && v.Marca.ToLower().Contains(term)))
                    .Take(5)
                    .Select(v => new
                    {
                        id = v.ID_Veiculo,
                        placa = v.Placa ?? "",
                        modelo = v.Modelo ?? "",
                        marca = v.Marca ?? "",
                        clienteNome = v.ID_Cliente != null ? v.ID_Cliente.Nome : "",
                        linkProntuario = $"/Veiculos/Prontuario?id={v.ID_Veiculo}",
                        linkNovaOS = $"/Servicos/Cadastrar?veiculoId={v.ID_Veiculo}&clienteId={(v.ID_Cliente != null ? v.ID_Cliente.ID_Cliente : "")}"
                    })
                    .ToListAsync();

                // 3. Serviços (número da OS, código pedido, ou placa/cliente)
                var queryServicos = _context.Servico
                    .Include(s => s.ID_Cliente)
                    .Include(s => s.ID_Veiculo)
                    .AsNoTracking()
                    .AsQueryable();

                if (int.TryParse(termSemTraco, out int osNum))
                {
                    queryServicos = queryServicos.Where(s => s.ID_Servico == osNum || (s.Cod_Pedido != null && s.Cod_Pedido == osNum));
                }
                else
                {
                    queryServicos = queryServicos.Where(s =>
                        (s.ID_Cliente != null && s.ID_Cliente.Nome.ToLower().Contains(term)) ||
                        (s.ID_Veiculo != null && s.ID_Veiculo.Placa != null && (s.ID_Veiculo.Placa.ToLower().Contains(term) || s.ID_Veiculo.Placa.Replace("-", "").ToLower().Contains(termSemTraco))) ||
                        (s.DefeitoReclamado != null && s.DefeitoReclamado.ToLower().Contains(term)));
                }

                var servicos = await queryServicos
                    .OrderByDescending(s => s.Dt_Entrada)
                    .Take(5)
                    .Select(s => new
                    {
                        id = s.ID_Servico,
                        codPedido = s.Cod_Pedido.HasValue ? s.Cod_Pedido.Value.ToString() : s.ID_Servico.ToString("D5"),
                        clienteNome = s.ID_Cliente != null ? s.ID_Cliente.Nome : "N/A",
                        veiculo = s.ID_Veiculo != null ? $"{s.ID_Veiculo.Marca} {s.ID_Veiculo.Modelo} ({s.ID_Veiculo.Placa})" : "N/A",
                        status = s.Status.HasValue ? (int)s.Status.Value : 0,
                        statusNome = s.Status.HasValue ? s.Status.Value.ToString() : "N/A",
                        dtEntrada = s.Dt_Entrada.ToString("dd/MM/yyyy"),
                        link = $"/Servicos/Visualizar?id={s.ID_Servico}"
                    })
                    .ToListAsync();

                return Ok(new { clientes, veiculos, servicos });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro na busca global.");
                return StatusCode(500, "Não foi possível realizar a busca no momento.");
            }
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [Route("Home/Error404")]
        public IActionResult Error404()
        {
            return View("Error404");
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class CategoriaServicoViewModel
    {
        public string Categoria { get; set; } = "";
        public int Quantidade { get; set; }
    }

    public class UltimoCadastroViewModel
    {
        public string Tipo { get; set; } = "";
        public string NomeDescricao { get; set; } = "";
        public string Data { get; set; } = "";
        public string Link { get; set; } = "";
    }

    public class ServicoAtivoViewModel
    {
        public int ID_Servico { get; set; }
        public string ClienteNome { get; set; } = "";
        public string VeiculoDescricao { get; set; } = "";
        public string Placa { get; set; } = "";
        public TorqueOS_Domain.Entities.StatusServico Status { get; set; }
        public string Dt_Entrada { get; set; } = "";
        public decimal ValorTotal { get; set; }
    }
}