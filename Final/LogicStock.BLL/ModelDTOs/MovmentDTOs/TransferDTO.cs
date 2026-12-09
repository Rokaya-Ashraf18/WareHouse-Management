using LogicStock.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LogicStock.BLL.ModelDTOs.MovmentDTOs
{
    public class TransferDTO
    {
        [Required]
        public int FromWarehouseId { get; set; }
        [Required]
        public int ToWarehouseId { get; set; }
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
     
    }
}
