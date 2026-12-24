using Microsoft.AspNetCore.Mvc;

namespace MyWebApp.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
