using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.WarehouseDTOs
{
    public class WarehouseDTO
    {
        public int WarehouseId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string ManagerName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
