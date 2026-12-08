using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Contact()
        {
            ViewData["Message"] = "Sua página de contato.";
            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Message"] = "Seja bem-vindo às definições de política de privacidade de nossa instituição!";
            return View();
        }
    }
}
