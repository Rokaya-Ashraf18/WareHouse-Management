using LogicStock.BLL.ModelDTOs.ResponseDTOs;
using LogicStock.BLL.ModelDTOs.WarehouseDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Abstraction
{
    public interface IWarehouseService
    {
        Task<ResponseDTO<List<WarehouseDTO>>> GetAllWarehouses();
        Task<ResponseDTO<WarehouseDTO>> GetWarehouseById(int id);
        Task<ResponseDTO<WarehouseDTO>> CreateWarehouse(CreateWarehouseDTO dto);
        Task<ResponseDTO<WarehouseDTO>> UpdateWarehouse(int id, UpdateWarehouseDTO dto);
        Task<ResponseDTO<List<WarehouseDTO>>> GetActiveWarehouses();
    }
}
