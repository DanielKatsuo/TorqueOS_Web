using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS.Models;
using TorqueOS_Infra.Data;
using TorqueOS_Domain.Entities;
using System.Collections.Generic;

namespace TorqueOS.Controllers
{
    [Authorize]
    [Controller]
    public class HomeController(DataContext context) : Controller
    {
        private readonly DataContext _context = context;

        public async Task<IActionResult> Index()
        {
            // 1. Contadores Reais
            var totalClientes = await _context.Cliente.CountAsync();
            var totalVeiculos = await _context.Veiculo.CountAsync();
            var totalServicos = await _context.Servico.CountAsync();
            var servicosConcluidos = await _context.Servico.CountAsync(s => s.Status == TorqueOS_Domain.Entities.StatusServico.Concluido);
            
            ViewBag.TotalClientes = totalClientes;
            ViewBag.TotalVeiculos = totalVeiculos;
            ViewBag.TotalServicos = totalServicos;
            ViewBag.ServicosConcluidos = servicosConcluidos;

            // 2. Serviços por categoria
            var servicosPorCategoria = await _context.ItemServico
                .GroupBy(i => i.Tipo)
                .Select(g => new CategoriaServicoViewModel { Categoria = g.Key ?? "Outros", Quantidade = g.Count() })
                .OrderByDescending(x => x.Quantidade)
                .Take(3)
                .ToListAsync();

            // Fallback se não houver dados
            if (servicosPorCategoria.Count == 0)
            {
                servicosPorCategoria.Add(new CategoriaServicoViewModel { Categoria = "Manutenção Geral", Quantidade = 0 });
                servicosPorCategoria.Add(new CategoriaServicoViewModel { Categoria = "Troca de Óleo", Quantidade = 0 });
                servicosPorCategoria.Add(new CategoriaServicoViewModel { Categoria = "Revisão Elétrica", Quantidade = 0 });
            }
            
            ViewBag.ServicosPorCategoria = servicosPorCategoria;

            // 3. Últimos Cadastros
            var ultimosClientes = await _context.Cliente
                .OrderByDescending(c => c.ID_Cliente)
                .Take(3)
                .Select(c => new UltimoCadastroViewModel
                {
                    Tipo = "Cliente",
                    NomeDescricao = c.Nome,
                    Data = c.DT_Cadastro.ToString("dd/MM/yyyy HH:mm"),
                    Link = $"/Clientes"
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
                    Link = $"/Veiculos"
                })
                .ToListAsync();

            var ultimosCadastros = ultimosClientes.Concat(ultimosVeiculos).Take(5).ToList();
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
}
