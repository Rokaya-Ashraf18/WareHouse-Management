using LogicStock.BLL;
using LogicStock.BLL.Constants;
using LogicStock.BLL.ModelVM.MovmentDTOs;
using LogicStock.BLL.Services.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = Roles.Admin + "," + Roles.Storekeeper)]
public class IssuingController : Controller
{
    private readonly IOutBoundService outBoundService;

    public IssuingController(IOutBoundService outBoundService)
    {
        this.outBoundService = outBoundService;
    }

    // GET: Issuing/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Issuing/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OutBoundDTO dto)
    {
        // DTO Constraints Validation
        if (!ModelState.IsValid)
            return View(dto);

        // Business Validation
        var errors = await outBoundService.ValidateAsync(dto);

        if (errors.Any())
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError("", error);
            }

            return View(dto);
        }

        // Issue Stock
        var result = await outBoundService.IssueStockAsync(dto);

        if (!result)
        {
            TempData["Error"] = "Failed to issue stock.";
            return View("Error");
        }

        TempData["Success"] = "Stock issued successfully.";

        return View("Confirmation", dto);
    }
}