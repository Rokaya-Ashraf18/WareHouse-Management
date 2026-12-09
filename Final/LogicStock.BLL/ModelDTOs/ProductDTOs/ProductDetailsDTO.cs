using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.ProductDTOs
{

    namespace LogicStock.BLL.ModelDTOs.ProductDTOs
    {
        public class ProductDetailsDTO
        {
            public int Id { get; set; }
            public string SKU { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public string SupplierName { get; set; }
            public string Unit { get; set; }
            public decimal MinimumStock { get; set; }
            public decimal CostPrice { get; set; }
            public decimal SalePrice { get; set; }
            public bool IsActive { get; set; }

            public ICollection<ProductBalanceDTO> WarehouseBalances { get; set; }
        }
    }

}
