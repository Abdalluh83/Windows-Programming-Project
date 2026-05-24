using Microsoft.AspNetCore.Mvc;

namespace WindowsProgramming.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
