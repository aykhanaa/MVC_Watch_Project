using Microsoft.AspNetCore.Mvc;

namespace KarmaWatchFinalApp.Areas.Admin.Controllers
{
    public class ErrorController : MainController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
