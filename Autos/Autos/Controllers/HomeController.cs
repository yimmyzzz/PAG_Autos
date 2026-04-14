using Microsoft.AspNetCore.Mvc;

namespace Mi_primer_app.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Clasicos()
        {
            return View();
        }

        public IActionResult Deportivos()
        {
            return View();
        }

        public IActionResult Lujo()
        {
            return View();
        }

        public IActionResult Modernos()
        {
            return View();
        }

        public IActionResult Exclusivo()
        {
            return View();
        }
    }
}