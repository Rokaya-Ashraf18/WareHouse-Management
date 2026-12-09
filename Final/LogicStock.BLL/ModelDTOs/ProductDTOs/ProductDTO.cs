using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.ProductDTOs
{

    namespace LogicStock.BLL.ModelDTOs.ProductDTOs
    {
        public class ProductDTO
        {
            public int Id { get; set; }
            public string SKU { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public string Unit { get; set; }
            public decimal MinimumStock { get; set; }
            public bool IsActive { get; set; }
        }
    }

}
