using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers
{
    public class HomeController : Controller
    {
        // Pantalla de inicio con acceso a los 3 módulos
        public IActionResult Index()
        {
            return View();
        }

        // Página de error genérica (usada por app.UseExceptionHandler)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
