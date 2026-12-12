using LogicStock.BLL;
using LogicStock.BLL.Constants;
using LogicStock.BLL.ModelDTOs.WarehouseDTOs;
using LogicStock.BLL.Services.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
public class WarehouseController : Controller
{
    private readonly IWarehouseService warehouseService;

    public WarehouseController(IWarehouseService warehouseService)
    {
        this.warehouseService = warehouseService;
    }

    // GET: Warehouse
    public async Task<IActionResult> Index()
    {
        var response = await warehouseService.GetAllWarehouses();

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }

    // GET: Warehouse/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var response = await warehouseService.GetWarehouseById(id);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }

    // GET: Warehouse/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Warehouse/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(CreateWarehouseDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await warehouseService.CreateWarehouse(dto);

        if (!response.IsSuccess)
        {
            ModelState.AddModelError("",
                string.Join(", ", response.Message ?? new List<string>()));

            return View(dto);
        }

        TempData["Success"] = "Warehouse created successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Warehouse/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var response = await warehouseService.GetWarehouseById(id);

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());

            return View("Error");
        }

        return View(response.Data);
    }

    // POST: Warehouse/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Edit(int id, UpdateWarehouseDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await warehouseService.UpdateWarehouse(id, dto);

        if (!response.IsSuccess)
        {
            ModelState.AddModelError("",
                string.Join(", ", response.Message ?? new List<string>()));

            return View(dto);
        }

        TempData["Success"] = "Warehouse updated successfully.";

        return RedirectToAction(nameof(Index));
    }
}