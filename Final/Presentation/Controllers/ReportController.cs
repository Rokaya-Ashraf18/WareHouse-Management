using LogicStock.BLL;
using LogicStock.BLL.Constants;
using LogicStock.BLL.ModelDTOs.ReportDTOs;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.DAL.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = Roles.Admin + "," +
                   Roles.WarehouseManager + "," +
                   Roles.Viewer)]
public class ReportsController : Controller
{
    private readonly IReportsService reportsService;

    public ReportsController(IReportsService reportsService)
    {
        this.reportsService = reportsService;
    }

    // GET: Reports/StockLevels
    public async Task<IActionResult> StockLevels(int? warehouseId, int? productId)
    {
        if (warehouseId <= 0 || productId <= 0)
            return BadRequest("Invalid filter values.");

        var response = await reportsService.GetStockLevelsReport(
            warehouseId, productId);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }

    // GET: Reports/StockMovements
    public async Task<IActionResult> StockMovements(
        int? warehouseId,
        MovementType? movementType,
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (warehouseId <= 0)
            return BadRequest("Invalid warehouse ID.");

        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            ModelState.AddModelError(
                "fromDate",
                "From date cannot be greater than To date.");

            return BadRequest(ModelState);
        }

        var response = await reportsService.GetStockMovementsReport(
            warehouseId, movementType, fromDate, toDate);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }

    // GET: Reports/LowStock
    public async Task<IActionResult> LowStock(int? warehouseId, int? productId)
    {
        if (warehouseId <= 0 || productId <= 0)
            return BadRequest("Invalid filter values.");

        var response = await reportsService.GetLowStockReport(
            warehouseId, productId);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }

    // GET: Reports/Transfers
    public async Task<IActionResult> Transfers(
        int? warehouseId,
        TransferStatus? status,
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (warehouseId <= 0)
            return BadRequest("Invalid warehouse ID.");

        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            ModelState.AddModelError(
                "fromDate",
                "From date cannot be greater than To date.");

            return BadRequest(ModelState);
        }

        var response = await reportsService.GetTransfersReport(
            warehouseId, status, fromDate, toDate);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }

    // GET: Reports/AnnualStockCount
    public async Task<IActionResult> AnnualStockCount(int warehouseId, int year)
    {
        if (warehouseId <= 0 || year <= 0)
            return BadRequest("Invalid warehouse ID or year.");

        var response = await reportsService.GetAnnualStockCountReport(
            warehouseId, year);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }
}