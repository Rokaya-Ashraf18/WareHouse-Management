using Microsoft.AspNetCore.Mvc;

namespace LogicStock.PL.Controllers
{
    public class StockCountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
