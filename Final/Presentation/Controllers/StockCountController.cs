using Microsoft.AspNetCore.Mvc;
using LogicStock.BLL;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.BLL.ModelDTOs.StockCountDtos;
using LogicStock.BLL.ModelDTOs.StockCountDTOs;

public class StockCountController : Controller
{
    private readonly IStockCountService stockCountService;

    public StockCountController(IStockCountService stockCountService)
    {
        this.stockCountService = stockCountService;
    }

    // GET: StockCount/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: StockCount/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStockCountDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var errors = await stockCountService.ValidatCount(dto);

        if (errors.Any())
        {
            foreach (var error in errors)
                ModelState.AddModelError("", error);

            return View(dto);
        }

        var response = await stockCountService.CreateCount(dto);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View("CreateConfirmation", response.Data);
    }

    // POST: StockCount/Approve/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        if (id <= 0)
            return BadRequest();

        var response = await stockCountService.ApproveCount(id);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View("ApproveConfirmation", response.Data);
    }

    // POST: StockCount/Complete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        if (id <= 0)
            return BadRequest();

        var response = await stockCountService.CompletStockCount(id);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View("CompleteConfirmation", response.Data);
    }

    // POST: StockCount/Cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        if (id <= 0)
            return BadRequest();

        var response = await stockCountService.CancelStockCount(id);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        TempData["Success"] = "Stock count cancelled successfully.";

        return RedirectToAction(nameof(Create));
    }
}