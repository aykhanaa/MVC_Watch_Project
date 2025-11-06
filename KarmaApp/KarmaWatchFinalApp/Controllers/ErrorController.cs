using Microsoft.AspNetCore.Mvc;

namespace KarmaWatchFinalApp.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
