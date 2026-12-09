using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.ReportDTOs
{

    public class LowStockReportDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string WarehouseName { get; set; } = null!;
        public decimal CurrentQuantity { get; set; }
        public decimal MinStockLevel { get; set; }
        public string Unit { get; set; } = null!;
    }

}
