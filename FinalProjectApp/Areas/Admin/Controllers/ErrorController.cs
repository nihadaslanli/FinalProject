using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Areas.Admin.Controllers
{
	public class ErrorController : MainController
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
