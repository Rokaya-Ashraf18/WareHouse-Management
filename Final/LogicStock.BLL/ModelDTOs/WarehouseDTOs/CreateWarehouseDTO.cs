using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.WarehouseDTOs
{
     public class CreateWarehouseDTO
        {
            [Required]
            public string Code { get; set; } = null!;

            [Required]
            public string Name { get; set; } = null!;

            [Required]
            public string Location { get; set; } = null!;

            [Required]
            public string ManagerName { get; set; } = null!;

            public bool IsActive { get; set; } = true;
        }
    }

