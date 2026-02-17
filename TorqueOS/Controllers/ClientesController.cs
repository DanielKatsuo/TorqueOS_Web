using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TorqueOS.Models.Clientes;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS.Controllers
{
    [Controller]
    public class ClientesController(IMapper map, IClientesService service) : Controller
    {
        private readonly IClientesService _service = service;
        private readonly IMapper _map = map;

        public IActionResult Index()
        {
            return View();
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
                    return BadRequest(ModelState);
                }
                var request = _map.Map<CadastrarClientesDTO>(dados);
                await _service.AdicionarClientes(request);
                return Ok();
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
                await _service.AtualizarCliente(request); //TODO: UpdateCliente
                return Ok();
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

        public async Task<IActionResult> ObterTabela(int pagina = 1)
        {
            try
            {
                int tamanhoPagina = 10;
                var retorno = await _service.ObterClientesParaGrid(pagina, tamanhoPagina);
                var totalClientes = await _service.GetTotalClientes();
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
    }
}
