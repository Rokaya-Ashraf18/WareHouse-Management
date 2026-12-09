using Microsoft.AspNetCore.Mvc;

namespace LogicStock.PL.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
