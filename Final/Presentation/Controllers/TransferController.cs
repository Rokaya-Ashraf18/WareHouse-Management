using LogicStock.BLL;
using LogicStock.BLL.Constants;
using LogicStock.BLL.ModelDTOs.MovmentDTOs;
using LogicStock.BLL.Services.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class TransferController : Controller
{
    private readonly ITransferService transferService;

    public TransferController(ITransferService transferService)
    {
        this.transferService = transferService;
    }

    // GET: Transfer/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Transfer/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.Storekeeper)]
    public async Task<IActionResult> Create(TransferDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var errors = await transferService.ValidateAsync(dto);

        if (errors.Any())
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError("", error);
            }

            return View(dto);
        }

        var result = await transferService.CreateTransferAsync(dto);

        if (!result)
        {
            TempData["Error"] = "Failed to create transfer request.";
            return View("Error");
        }

        TempData["Success"] = "Transfer request created successfully.";

        return RedirectToAction(nameof(Create));
    }

    // POST: Transfer/Approve/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await transferService.ApproveTransferAsync(id);

        if (!result)
        {
            TempData["Error"] = "Failed to approve transfer.";
            return View("Error");
        }

        TempData["Success"] = "Transfer approved successfully.";

        return RedirectToAction(nameof(Create));
    }

    // POST: Transfer/Complete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Complete(int id)
    {
        var result = await transferService.CompleteTransferAsync(id);

        if (!result)
        {
            TempData["Error"] = "Failed to complete transfer.";
            return View("Error");
        }

        TempData["Success"] = "Transfer completed successfully.";

        return RedirectToAction(nameof(Create));
    }

    // POST: Transfer/Cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await transferService.CancelTransferAsync(id);

        if (!result)
        {
            TempData["Error"] = "Failed to cancel transfer.";
            return View("Error");
        }

        TempData["Success"] = "Transfer cancelled successfully.";

        return RedirectToAction(nameof(Create));
    }
}