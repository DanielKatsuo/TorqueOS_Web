using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public class HomeController(DataContext context) : Controller
    {
        private readonly DataContext _context = context;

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
            var servicosAtivos = await _context.Servico
                .Include(s => s.ID_Cliente)
                .Include(s => s.ID_Veiculo)
                .Where(s => s.Status == StatusServico.Orcamento || s.Status == StatusServico.NaFila || s.Status == StatusServico.EmAndamento)
                .OrderBy(s => s.Status == StatusServico.EmAndamento ? 0 : (s.Status == StatusServico.NaFila ? 1 : 2))
                .ThenBy(s => s.Dt_Entrada)
                .Take(5)
                .Select(s => new ServicoAtivoViewModel
                {
                    ID_Servico = s.ID_Servico,
                    ClienteNome = s.ID_Cliente != null ? s.ID_Cliente.Nome : "Cliente Não Informado",
                    VeiculoDescricao = s.ID_Veiculo != null ? $"{s.ID_Veiculo.Marca} {s.ID_Veiculo.Modelo}" : "Veículo",
                    Placa = s.ID_Veiculo != null ? s.ID_Veiculo.Placa : "",
                    Status = s.Status ?? StatusServico.NaFila,
                    Dt_Entrada = s.Dt_Entrada.ToString("dd/MM/yyyy")
                })
                .ToListAsync();

            ViewBag.ServicosAtivos = servicosAtivos;

            // 5. Serviços por categoria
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

        public IActionResult Privacy()
        {
            return View();
        }

        [Route("Home/Error404")]
        public IActionResult Error404()
        {
            return View("Error404");
        }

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
    }
}