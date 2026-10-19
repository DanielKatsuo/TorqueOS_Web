using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TorqueOS.Models.Clientes;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS.Controllers
{
    [Authorize]
    [Controller]
    public class ClientesController(IMapper map, IClientesService service, TorqueOS_Infra.Data.DataContext context) : Controller
    {
        private readonly IClientesService _service = service;
        private readonly IMapper _map = map;
        private readonly TorqueOS_Infra.Data.DataContext _context = context;

        public IActionResult Index()
        {
            return View("../Clientes/Index");
        }

        [HttpGet]
        public async Task<IActionResult> Visualizar(int id)
        {
            try
            {
                var cliente = await _service.ObterClienteUnico(id);
                if (cliente == null)
                {
                    return NotFound();
                }

                var veiculos = await _context.Veiculo
                    .Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == id)
                    .ToListAsync();

                var servicos = await _context.Servico
                    .Where(s => s.ID_Cliente != null && s.ID_Cliente.ID_Cliente == id)
                    .OrderByDescending(s => s.Dt_Entrada)
                    .ToListAsync();

                ViewBag.Veiculos = veiculos;
                ViewBag.Servicos = servicos;
                return View("../Clientes/Visualizar", cliente);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarCliente(CadastrarEditarClientes dados)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var erros = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return BadRequest(string.IsNullOrWhiteSpace(erros) ? "Dados inválidos." : erros);
                }
                var request = _map.Map<CadastrarClientesDTO>(dados);
                var novoId = await _service.AdicionarClientes(request);
                return Ok(new
                {
                    id = novoId,
                    nome = dados.NomeCliente?.Trim(),
                    telefone = dados.Telefone
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SalvarAlteracaoCliente(CadastrarEditarClientes dados)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var request = _map.Map<CadastrarClientesDTO>(dados);
                var response = await _service.AtualizarCliente(request);
                if (response is true)
                {
                    return Ok();
                }
                else
                {
                    return NotFound("Cliente não alterado");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditarCliente(int id)
        {
            try
            {
                var cliente = await _service.ObterClienteUnico(id);
                var retorno = _map.Map<CadastrarEditarClientes>(cliente);
                return View("../Clientes/Editar", retorno);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public async Task<IActionResult> ObterTabela(int pagina = 1, string? termoPesquisa = null)
        {
            try
            {
                int tamanhoPagina = 10;
                var retorno = await _service.ObterClientesParaGrid(pagina, tamanhoPagina, termoPesquisa);
                var totalClientes = await _service.GetTotalClientes(termoPesquisa);
                var conversao = _map.Map<IEnumerable<VisualizarClientes>>(retorno);
                var viewModel = new PaginacaoTabela<VisualizarClientes>
                {
                    Itens = conversao,
                    PaginaAtual = pagina,
                    TotalPaginas = (int)Math.Ceiling(totalClientes / (double)tamanhoPagina)
                };

                return PartialView("../Clientes/Partials/_PartialTabela", viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarClientesParaSelect(string q)
        {
            try
            {
                // Busca até 20 clientes que dão match com "q"
                var clientes = await _service.ObterClientesParaGrid(1, 20, q);
                var resultado = clientes.Select(c => new
                {
                    id = c.IdCliente,
                    nome = c.NomeCliente,
                    telefone = c.Telefone
                });
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterDadosParaExclusao(int id)
        {
            try
            {
                var (veiculosCount, servicosCount) = await _service.ObterContagemParaExclusao(id);
                return Ok(new { veiculosCount, servicosCount });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExcluirCliente(int id)
        {
            try
            {
                var (veiculosCount, servicosCount) = await _service.ObterContagemParaExclusao(id);
                if (veiculosCount > 0 || servicosCount > 0)
                {
                    var msg = "Não é permitido excluir este cliente porque existem ";
                    var motivos = new List<string>();
                    if (veiculosCount > 0) motivos.Add($"{veiculosCount} veículo(s)");
                    if (servicosCount > 0) motivos.Add($"{servicosCount} ordem(ns) de serviço");
                    msg += string.Join(" e ", motivos) + " associado(s). Remova os vínculos primeiro.";
                    return BadRequest(msg);
                }

                await _service.ExcluirCliente(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
