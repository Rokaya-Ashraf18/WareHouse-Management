using Microsoft.AspNetCore.Mvc;

namespace LogicStock.PL.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
