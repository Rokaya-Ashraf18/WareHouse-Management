using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.StockCountDTOs
{
    public class CreateStockCountItemDTO
    {
        public int ProductId { get; set; }
        public decimal CountedQty { get; set; }

    }
}
