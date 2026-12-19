using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
// modification
// [AllowAnonymous]
public class HomeController : Controller
{
    // GET: / (Screen directory / landing page)
    public IActionResult Index()
    {
        return View();
    }

    // GET: Home/DesignSystem
    public IActionResult DesignSystem()
    {
        return View();
    }

    // GET: Home/UserJourneys
    public IActionResult UserJourneys()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // GET: Home/Error  (used by app.UseExceptionHandler)
    public IActionResult Error()
    {
        return View();
    }
}
