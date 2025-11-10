using Microsoft.AspNetCore.Mvc;

namespace MyDashboardApp.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
