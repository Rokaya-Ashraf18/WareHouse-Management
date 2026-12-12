using LogicStock.BLL;
using LogicStock.BLL.Constants;
using LogicStock.BLL.ModelDTOs.ProductDTOs.LogicStock.BLL.ModelDTOs.ProductDTOs;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.BLL.Services.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = Roles.Admin)]
public class ProductController : Controller
{
    private readonly IProductService productService;
    private QRCodeService _qrCodeService;

    public ProductController(IProductService productService, QRCodeService qrCodeService)
    {
        this.productService = productService;
        _qrCodeService = qrCodeService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await productService.GetAllProducts();

        return View(products);
    }

    // GET: Product/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var product = await productService.GetProductDetails(id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    // GET: Product/GetBySKU?sku=...
    public async Task<IActionResult> GetBySKU(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return BadRequest("SKU is required.");

        var product = await productService.GetProductBySKU(sku);

        if (product == null)
            return NotFound();

        return View(product);
    }

    // GET: Product/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var result = await productService.CreateProduct(dto);

        if (!result)
        {
            ModelState.AddModelError("", "Failed to create product.");
            return View(dto);
        }

        TempData["Success"] = "Product created successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Product/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await productService.GetProductById(id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    // POST: Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var result = await productService.UpdateProduct(id, dto);

        if (!result)
        {
            ModelState.AddModelError("", "Failed to update product.");
            return View(dto);
        }

        TempData["Success"] = "Product updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // POST: Product/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await productService.DeleteProduct(id);

        if (!result)
        {
            TempData["Error"] = "Failed to delete product.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Product deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult GenerateQR(int id)
    {
        var url = Url.Action(
            "Details",
            "Product",
            new { id },
            Request.Scheme);

        var qrCode = _qrCodeService.GenerateQRCode(url!);

        return File(qrCode, "image/png");
    }
}