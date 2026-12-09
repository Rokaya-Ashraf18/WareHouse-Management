using AutoMapper;
using LogicStock.BLL.ModelDTOs.ResponseDTOs;
using LogicStock.BLL.ModelDTOs.WarehouseDTOs;
using System;
using System.Collections.Generic;
using System.Text;



    namespace LogicStock.BLL.Services
    {
        public class WarehouseService : IWarehouseService
        {
            private readonly IRepository<Warehouse> warehouseRepo;
            private readonly IMapper mapper;

            public WarehouseService(
                IRepository<Warehouse> warehouseRepo,
                IMapper mapper)
            {
                this.warehouseRepo = warehouseRepo;
                this.mapper = mapper;
            }

            public async Task<ResponseDTO<List<WarehouseDTO>>> GetAllWarehouses()
            {
                var warehouses = await warehouseRepo.GetAllAsync();

                var result = mapper.Map<List<WarehouseDTO>>(warehouses);

                return new ResponseDTO<List<WarehouseDTO>>(
                    true, null, result);
            }

            public async Task<ResponseDTO<WarehouseDTO>> GetWarehouseById(int id)
            {
                var warehouse = await warehouseRepo.GetByIdAsync(id);

                if (warehouse is null)
                    return new ResponseDTO<WarehouseDTO>(
                        false, new List<string> { "Warehouse Not Found" }, null);

                var result = mapper.Map<WarehouseDTO>(warehouse);

                return new ResponseDTO<WarehouseDTO>(
                    true, null, result);
            }

            public async Task<ResponseDTO<WarehouseDTO>> CreateWarehouse(
                CreateWarehouseDTO dto)
            {
                var warehouses = await warehouseRepo.GetAllAsync();

                bool codeExists = warehouses.Any(w =>
                    w.Code.Equals(dto.Code, StringComparison.OrdinalIgnoreCase));

                if (codeExists)
                    return new ResponseDTO<WarehouseDTO>(
                        false, new List<string> { "Warehouse Code Already Exists" }, null);

                var warehouse = mapper.Map<Warehouse>(dto);

                await warehouseRepo.AddAsync(warehouse);
                await warehouseRepo.SaveAsync();

                var result = mapper.Map<WarehouseDTO>(warehouse);

                return new ResponseDTO<WarehouseDTO>(
                    true, null, result);
            }

            public async Task<ResponseDTO<WarehouseDTO>> UpdateWarehouse(
                int id, UpdateWarehouseDTO dto)
            {
                var warehouse = await warehouseRepo.GetByIdAsync(id);

                if (warehouse is null)
                    return new ResponseDTO<WarehouseDTO>(
                        false, new List<string> { "Warehouse Not Found" }, null);

                mapper.Map(dto, warehouse);

                await warehouseRepo.Update(id,warehouse);
                await warehouseRepo.SaveAsync();

                var result = mapper.Map<WarehouseDTO>(warehouse);

                return new ResponseDTO<WarehouseDTO>(
                    true, new List<string>(), result);
            }

            public async Task<ResponseDTO<List<WarehouseDTO>>> GetActiveWarehouses()
            {
                var warehouses = await warehouseRepo.GetAllAsync();

                var activeWarehouses = warehouses
                    .Where(w => w.IsActive)
                    .ToList();

                var result = mapper.Map<List<WarehouseDTO>>(activeWarehouses);

                return new ResponseDTO<List<WarehouseDTO>>(
                    true, new List<string>(), result);
            }
        }
    }

