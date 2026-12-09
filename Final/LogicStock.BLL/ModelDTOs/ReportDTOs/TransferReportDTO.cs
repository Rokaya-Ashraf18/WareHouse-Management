using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.ReportDTOs
{

    public class TransferReportDTO
    {
        public int TransferId { get; set; }
        public string FromWarehouse { get; set; } = null!;
        public string ToWarehouse { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public decimal Quantity { get; set; }
        public TransferStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

}
