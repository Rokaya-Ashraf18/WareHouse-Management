using LogicStock.BLL;
using LogicStock.BLL.Constants;
using LogicStock.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = Roles.Admin)]
public class SupplierController : Controller
{
    private readonly ISupplierService supplierService;

    public SupplierController(ISupplierService supplierService)
    {
        this.supplierService = supplierService;
    }

    // GET: Supplier
    public async Task<IActionResult> Index()
    {
        var response = await supplierService.GetAllSuppliers();

        if (!response.IsSuccess)
        {
            TempData["Error"] = string.Join(", ",
                response.Message ?? new List<string>());
            return View(TempData["Error"]);
        }

        return View(response.Data);
    }

    // GET: Supplier/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var response = await supplierService.GetSupplierById(id);

        if (!response.IsSuccess || response.Data == null)
            return NotFound();

        return View(response.Data);
    }

    // GET: Supplier/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Supplier/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSupplierDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await supplierService.CreateSupplier(dto);

        if (!response.IsSuccess)
        {
            AddErrors(response.Message);
            return View(dto);
        }

        TempData["Success"] = "Supplier created successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Supplier/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var response = await supplierService.GetSupplierById(id);

        if (!response.IsSuccess || response.Data == null)
            return NotFound();

        return View(response.Data);
    }

    // POST: Supplier/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateSupplierDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await supplierService.UpdateSupplier(id, dto);

        if (!response.IsSuccess)
        {
            AddErrors(response.Message);
            return View(dto);
        }

        TempData["Success"] = "Supplier updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Supplier/GetActiveSuppliers
    public async Task<IActionResult> GetActiveSuppliers()
    {
        var response = await supplierService.GetActiveSuppliers();

        if (!response.IsSuccess)
            return View(new List<SupplierDTO>());

        return View(response.Data);
    }

    private void AddErrors(List<string>? messages)
    {
        if (messages == null || messages.Count == 0)
        {
            ModelState.AddModelError("", "An error occurred.");
            return;
        }

        foreach (var message in messages)
        {
            ModelState.AddModelError("", message);
        }
    }
}