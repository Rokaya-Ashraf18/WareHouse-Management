using Microsoft.AspNetCore.Mvc;

namespace LogicStock.PL.Controllers
{
    public class SupplierController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
