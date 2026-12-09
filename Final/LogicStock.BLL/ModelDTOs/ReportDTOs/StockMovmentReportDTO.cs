using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.ReportDTOs
{

    public class StockMovementReportDTO
    {
        public int MovementId { get; set; }
        public string ProductName { get; set; } = null!;
        public string WarehouseName { get; set; } = null!;
        public MovementType MovementType { get; set; }
        public decimal Quantity { get; set; }
        public string ReferenceNo { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = null!;
    }

}
