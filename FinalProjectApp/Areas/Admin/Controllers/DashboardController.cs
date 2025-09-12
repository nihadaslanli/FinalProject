using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Areas.Admin.Controllers
{
	public class DashboardController : MainController
	{
		public IActionResult Index()

		{
			return View();
		}
	}
}
