using Microsoft.AspNetCore.Mvc;

namespace TorqueOS.Controllers
{
    [Controller]
    public class SegurancaController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
