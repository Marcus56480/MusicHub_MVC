using Microsoft.AspNetCore.Mvc;


namespace MusicHub_MVC.Controllers
{
    public class BibliotecaController : Controller
    {
   
        public IActionResult Biblioteca()
        {
            return View("Biblioteca");
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}