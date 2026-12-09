using Microsoft.AspNetCore.Mvc;

namespace LogicStock.PL.Controllers
{
    public class WarehouseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
