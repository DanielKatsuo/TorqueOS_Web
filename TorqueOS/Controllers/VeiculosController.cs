using Microsoft.AspNetCore.Mvc;

namespace TorqueOS.Controllers
{
    public class VeiculosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(TorqueOS.Models.VeiculoInsertViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // TODO: Chamar o Service de Veiculos para inserir no banco
                // var request = _map.Map<...>(model);
                // await _service.AdicionarVeiculo(request);
                
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
