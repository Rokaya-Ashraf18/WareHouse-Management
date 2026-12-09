using LogicStock.BLL.ModelVM.MovmentDTOs;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.DAL.Context;
using LogicStock.DAL.Entities;
using LogicStock.DAL.Entities.Enums;
using LogicStock.DAL.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;
using System.Data;


namespace LogicStock.BLL.Services.Implementation
{
    public class OutBoundService : IOutBoundService
    {
        private readonly IRepository<StockMovement> movmentepo;
        private readonly IRepository<StockLevel> levelRepo;
        private readonly IStockLevelRepo levelRepoSpecial;
     
        private readonly IRepository<Product> productRepo;
        private readonly IRepository<Warehouse> warehouseRepo;
        private readonly AppDbContext context;
        public OutBoundService(IRepository<StockMovement> movmentepo, IRepository<StockLevel> levelRepo, IStockLevelRepo levelRepoSpecial, IRepository<Supplier> supplierRepo, IRepository<Product> productRepo, IRepository<Warehouse> warehouseRepo, AppDbContext context)
        {
            this.movmentepo = movmentepo;
            this.levelRepo = levelRepo;
            this.levelRepoSpecial = levelRepoSpecial;
         
            this.productRepo = productRepo;
            this.warehouseRepo = warehouseRepo;
            this.context = context;
        }



        public async Task<bool> IssueStockAsync(OutBoundDTO outBound)
        {
            if (outBound is null)
                return false;

            var errors = await ValidateAsync(outBound);

            if (errors.Count > 0)
                return false;

            await using var transaction =
           await context.Database.BeginTransactionAsync(
             IsolationLevel.Serializable);

            try
            {
                var stocklevel =
                    await levelRepoSpecial.GetStockLevelByWharehouseAndProduct(
                        outBound.Warehouse.WarehouseId,
                        outBound.Product.ProductId);

                if (stocklevel is null ||
                    outBound.Quantity > stocklevel.Quantity)
                {
                 
                    return false;
                }

                // 1. Decrease Stock
                stocklevel.Quantity -= outBound.Quantity;

                await levelRepo.Update(
                    stocklevel.StockLevelId,
                    stocklevel);

                // 2. Create Stock Movement
                var stockMovement = new StockMovement()
                {
                    ProductId = outBound.Product.ProductId,
                    Product = outBound.Product,

                    Warehouse = outBound.Warehouse,
                    WarehouseId = outBound.Warehouse.WarehouseId,

                    MovementType = MovementType.Outbound,
                    Quantity = outBound.Quantity,
                    ReferenceNo = outBound.ReferenceNo,
                    CreatedAt = DateTime.Now
                };

                await movmentepo.AddAsync(stockMovement);

                // 3. Save Changes
                await movmentepo.SaveAsync();


                return true;
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<string>> ValidateAsync(OutBoundDTO dto)
        {
            var errors = new List<string>();
            if (dto.Quantity <= 0)
                errors.Add("Quantity Must Be Greater Than Zero");

            if (await productRepo.GetByIdAsync(dto.Product.ProductId) is null)
                errors.Add("Product Not Exist");
            if (await warehouseRepo.GetByIdAsync(dto.Warehouse.WarehouseId) is null)
                errors.Add("Warehouse Not Exist");
            return errors;
        }
    }
}
