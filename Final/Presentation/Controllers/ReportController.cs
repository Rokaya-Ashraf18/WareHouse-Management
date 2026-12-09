using Microsoft.AspNetCore.Mvc;

namespace LogicStock.PL.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
