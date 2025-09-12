using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
