using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.ReportDTOs
{

    public class AnnualStockCountReportDTO
    {
        public int CountId { get; set; }
        public string WarehouseName { get; set; } = null!;
        public DateTime CountDate { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal SystemQty { get; set; }
        public decimal CountedQty { get; set; }
        public decimal Difference { get; set; }
        public decimal Value { get; set; }
        public CountStatus Status { get; set; }
    }

}
