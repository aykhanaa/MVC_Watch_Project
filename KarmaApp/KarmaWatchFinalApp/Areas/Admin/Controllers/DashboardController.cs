using Microsoft.AspNetCore.Mvc;

namespace KarmaWatchFinalApp.Areas.Admin.Controllers
{
	public class DashboardController : MainController
	{
		public IActionResult Index()
		
		{
			return View();
		}
	}
}
