using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TorqueOS.Models.Clientes;
using TorqueOS_Domain.DTOs.Clientes;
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
        public async Task<IActionResult> CadastrarCliente(CadastrarClientes dados)
        {
            try
            {
                var request = _map.Map<CadastrarClientesDTO>(dados);
                await _service.AdicionarClientes(request);
                TempData["Sucesso"] = $"{dados.NomeCliente} adicionado com sucesso!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //public async Task<IActionResult> ObterTabela(int pagina = 1)
        //{
        //    int tamanhoPagina = 10;
        //}
    }
}
