using AutoMapper;
using LogicStock.BLL.ModelDTOs.ResponseDTOs;
using LogicStock.BLL.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Implementation
{
    public  class SupplierService:ISupplierService
    {
        private readonly IRepository<Supplier> supplierRepo;
        private readonly IMapper mapper;

        public SupplierService(IRepository<Supplier> supplierRepo, IMapper mapper)
        {
            this.supplierRepo = supplierRepo;
            this.mapper = mapper;
        }

        public async Task<ResponseDTO<List<SupplierDTO>>> GetAllSuppliers()
        {
            var suppliers = await supplierRepo.GetAllAsync();
            if (suppliers is null)
                return new ResponseDTO<List<SupplierDTO>>(
                false,new List<string> { "No Suppliers Founded Rigth Now"}, null);

            var result = mapper.Map<List<SupplierDTO>>(suppliers);

            return new ResponseDTO<List<SupplierDTO>>(
                true,
                new List<string>(),
                result);
        }
        public async Task<ResponseDTO<SupplierDTO>> GetSupplierById(int id)
        {
            var supplier = await supplierRepo.GetByIdAsync(id);

            if (supplier is null)
                return new ResponseDTO<SupplierDTO>(
                    false,
                    new List<string> { "Supplier Not Found" },
                    null);

            var result = mapper.Map<SupplierDTO>(supplier);

            return new ResponseDTO<SupplierDTO>(
                true,
                new List<string>(),
                result);
        }

        public async Task<ResponseDTO<SupplierDTO>> CreateSupplier(CreateSupplierDTO dto)
        {
            var supplier = mapper.Map<Supplier>(dto);

            await supplierRepo.AddAsync(supplier);
            await supplierRepo.SaveAsync();

            var result = mapper.Map<SupplierDTO>(supplier);

            return new ResponseDTO<SupplierDTO>(
                true,
                new List<string>(),
                result);
        }

        public async Task<ResponseDTO<SupplierDTO>> UpdateSupplier(int id, UpdateSupplierDTO dto)

            {
                var supplier = await supplierRepo.GetByIdAsync(id);

                if (supplier is null)
                    return new ResponseDTO<SupplierDTO>(
                        false,
                        new List<string> { "Supplier Not Found" },
                        null);

                mapper.Map(dto, supplier);

                await supplierRepo.Update(id,supplier);
                await supplierRepo.SaveAsync();

                var result = mapper.Map<SupplierDTO>(supplier);

                return new ResponseDTO<SupplierDTO>(
                    true,
                    new List<string>(), result);
            }
        public async Task<ResponseDTO<List<SupplierDTO>>> GetActiveSuppliers()
        {
            var suppliers = await supplierRepo.GetAllAsync();
            if (suppliers is null)
                return new ResponseDTO<List<SupplierDTO>>(false, new List<string> { "No Active Supplier Right Now" }, null);
            var activeSuppliers = suppliers
                .Where(s => s.IsActive)
                .ToList();

            var result = mapper.Map<List<SupplierDTO>>(activeSuppliers);

            return new ResponseDTO<List<SupplierDTO>>(
                true,
                new List<string>(),
                result);
        }


    }
}
