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
    }
}
