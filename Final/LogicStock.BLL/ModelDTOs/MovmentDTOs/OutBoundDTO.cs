using LogicStock.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelVM.MovmentDTOs
{
    public class OutBoundDTO
    {
        public Product Product { get; set; }
        public Warehouse Warehouse { get; set; }
        public decimal Quantity { get; set; }
        public string ?ReferenceNo { get; set; } 
      
    }
}
