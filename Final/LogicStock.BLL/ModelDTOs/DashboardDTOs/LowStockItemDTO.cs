public class LowStockItemDTO
{
    public string ProductName { get; set; } = null!;

    public string WarehouseName { get; set; } = null!;

    public decimal CurrentQuantity { get; set; }

    public decimal MinimumQuantity { get; set; }
}
