using LogicStock.BLL.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class DashboardController : Controller
{
    private readonly IDashboardService dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        this.dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(int? warehouseId)
    {
        if (warehouseId.HasValue && warehouseId.Value <= 0)
        {
            ModelState.AddModelError(
                "warehouseId",
                "Invalid warehouse ID."
            );

            return BadRequest(ModelState);
        }

        var response = await dashboardService.GetDashboardData(warehouseId);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(
                ", ",
                response.Message ?? new List<string>()
            );

            return View();
        }

        return View(response.Data);
    }
}