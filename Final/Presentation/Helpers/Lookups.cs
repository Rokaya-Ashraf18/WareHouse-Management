using LogicStock.DAL.Context;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Helpers
{
    // Fills the dropdown lists so users pick by name instead of typing IDs.
    public static class Lookups
    {
        public static async Task<SelectList> ProductList(this AppDbContext db, object? selected = null)
        {
            var items = await db.Products.AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new { Id = p.ProductId, Text = p.SKU + " - " + p.Name })
                .ToListAsync();
            return new SelectList(items, "Id", "Text", selected);
        }

        public static async Task<SelectList> SupplierList(this AppDbContext db, object? selected = null)
        {
            var items = await db.Suppliers.AsNoTracking()
                .OrderBy(s => s.Name)
                .Select(s => new { Id = s.SupplierId, Text = s.Name })
                .ToListAsync();
            return new SelectList(items, "Id", "Text", selected);
        }

        public static async Task<SelectList> WarehouseList(this AppDbContext db, object? selected = null)
        {
            var items = await db.Warehouses.AsNoTracking()
                .OrderBy(w => w.Name)
                .Select(w => new { Id = w.WarehouseId, Text = w.Code + " - " + w.Name })
                .ToListAsync();
            return new SelectList(items, "Id", "Text", selected);
        }
    }
}
