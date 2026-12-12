using LogicStock.BLL.Constants;
using LogicStock.BLL.DTOs.BoundVM;
using LogicStock.BLL.Services.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = Roles.Admin + "," + Roles.Storekeeper)]
public class ReceivingController : Controller
{
    private readonly IInBoundSrvice inBoundService;

    public ReceivingController(IInBoundSrvice inBoundService)
    {
        this.inBoundService = inBoundService;
    }

    // GET: Receiving/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Receiving/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InBoundDTO dto)
    {
        // DTO Constraints Validation
        if (!ModelState.IsValid)
            return View(dto);

        // Service Validation
        var errors = await inBoundService.ValidateAsync(dto);

        if (errors.Any())
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError("", error);
            }

            return View(dto);
        }

        // Receive Stock
        var result = await inBoundService.ReceiveStockAsync(dto);

        if (!result)
        {
            TempData["Error"] = "Failed to receive stock.";
            return View("Error");
        }

        TempData["Success"] = "Stock received successfully.";

        return View("Confirmation", dto);
    }
}