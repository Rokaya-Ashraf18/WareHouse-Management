using LogicStock.BLL.ModelDTOs.ResponseDTOs;
using LogicStock.BLL.ModelDTOs.StockCountDtos;
using LogicStock.BLL.ModelDTOs.StockCountDTOs;
using LogicStock.DAL.Repositories.Implementation;
using System.Net.WebSockets;

namespace LogicStock.BLL.Services.Implementation
{
    public class StockCountService : IStockCountService
    {
        private readonly IRepository<Warehouse> warehouseRepo;
        private readonly IRepository<StockLevel> StockLvelRepo;
        private readonly IRepository<StockMovement> stockMovmentRepo;
        private readonly IRepository<StockCount> stockCountRepo;
        private readonly IRepository<StockCountItem> stockCountItemRepo;
        private readonly IStockLevelRepo levelRepo;

        public StockCountService(IRepository<Warehouse> warehouseRepo, IRepository<StockLevel> stockLvelRepo, IRepository<StockMovement> stockMovmentRepo, IRepository<StockCount> stockCountRepo, IRepository<StockCountItem> stockCountItemRepo, IStockLevelRepo levelRepo)
        {
            this.warehouseRepo = warehouseRepo;
            StockLvelRepo = stockLvelRepo;
            this.stockMovmentRepo = stockMovmentRepo;
            this.stockCountRepo = stockCountRepo;
            this.stockCountItemRepo = stockCountItemRepo;
            this.levelRepo = levelRepo;
        }

        public async Task<ResponseDTO<List<StockCountItem>>> ApproveCount(int stockCountId)
        {
            var stockCount = await stockCountRepo.GetByIdAsync(stockCountId,x=>x.Items);
            if(stockCount is null )
                return new ResponseDTO<List<StockCountItem>>(false, new List<string> { "Invalid StockCountId" }, null);
            if (stockCount.Status != CountStatus.InProgress) 
                return new ResponseDTO<List<StockCountItem>> (false, new List<string> { "Invalid Count Process" }, null);

           
            await stockCountRepo.Update(stockCount.StockCountId, stockCount);
            foreach (var item in stockCount.Items)
            {
                var defferance = item.CountedQty - item.SystemQty;
                item.Difference = defferance;
            }
            stockCount.Status = CountStatus.Approved;
            await stockCountRepo.SaveAsync();

            return new ResponseDTO<List<StockCountItem>>(true, null, stockCount.Items.ToList());

        }

        public async Task<ResponseDTO<StockCount>> CancelStockCount(int stockCountId)
        {
            var stockCount = await stockCountRepo.GetByIdAsync(stockCountId);

            if (stockCount is null)
                return new(false, new List<string> { "Stock count not found" }, null);

            if (stockCount.Status != CountStatus.InProgress)
                return new(false, new List<string> { "Invalid cancellation process" }, null);

            stockCount.Status = CountStatus.Cancelled;

            await stockCountRepo.Update(stockCount.StockCountId, stockCount);
            await stockCountRepo.SaveAsync();

            return new(true, null, stockCount);
        }

        public async Task<ResponseDTO<List<StockMovement>>> CompletStockCount(int stockCountId)
        {
            var stockCount = await stockCountRepo.GetByIdAsync(
                stockCountId, x => x.Items);

            if (stockCount is null)
                return new(false, new List<string> { "Stock Count Not Valid" }, null);

            if (stockCount.Status != CountStatus.Approved)
                return new(false, new List<string> { "Stock Count Must Be Approved By Admin" }, null);

            var stockLevels = new List<(StockCountItem Item, StockLevel Level)>();

            // First: Validate all stock records
            foreach (var item in stockCount.Items)
            {
                var stockLevel = await levelRepo.GetStockLevelByWharehouseAndProduct(
                    stockCount.WarehouseId, item.ProductId);

                if (stockLevel is null)
                    return new(false, new List<string>
            {
                $"Stock record not found for product {item.ProductId}"
            }, null);

                stockLevels.Add((item, stockLevel));
            }

            // Second: Apply adjustments
            var movementList = new List<StockMovement>();

            foreach (var entry in stockLevels)
            {
                entry.Level.Quantity += entry.Item.Difference;

                await StockLvelRepo.Update(
                    entry.Level.StockLevelId, entry.Level);

                var movement = new StockMovement
                {
                    WarehouseId = stockCount.WarehouseId,
                    ProductId = entry.Item.ProductId,
                    CreatedAt = DateTime.Now,
                    MovementType = MovementType.Adjustment,
                    Quantity = entry.Item.Difference
                };

                movementList.Add(movement);
                await stockMovmentRepo.AddAsync(movement);
            }

            stockCount.Status = CountStatus.Completed;

            await stockCountRepo.Update(stockCountId, stockCount);

            // Single Unit of Work
            await stockCountRepo.SaveAsync();

            return new(true, null, movementList);
        }

     

        public async Task<ResponseDTO<StockCount>> CreateCount(CreateStockCountDTO dto)
        {
            var errors = await ValidatCount(dto);

            if (errors.Count > 0)
                return new ResponseDTO<StockCount>(false, errors, null);

            var items = new List<StockCountItem>();

            foreach (var item in dto.Items)
            {
                var stockLevel = await levelRepo
                    .GetStockLevelByWharehouseAndProduct(dto.WarehouseId, item.ProductId);

                items.Add(new StockCountItem
                {
                    ProductId = item.ProductId,
                    CountedQty = item.CountedQty,
                    SystemQty = stockLevel.Quantity,
                    Difference = 0
                });
            }

            var stockCount = new StockCount
            {
                WarehouseId = dto.WarehouseId,
                Items = items,
                CountDate = DateTime.Now,
                CountType = dto.CountType,
                Status = CountStatus.InProgress
            };

            await stockCountRepo.AddAsync(stockCount);
            await stockCountRepo.SaveAsync();

            return new ResponseDTO<StockCount>(true, null, stockCount);
        }


        public async Task<List<string>> ValidatCount(CreateStockCountDTO dto)
        {
            var errors = new List<string>();

            if (dto is null)
            {
                errors.Add("Count data is required");
                return errors;
            }

            var warehouse = await warehouseRepo.GetByIdAsync(dto.WarehouseId);

            if (warehouse is null)
                errors.Add("Warehouse does not exist");

            if (dto.Items is null || !dto.Items.Any())
            {
                errors.Add("At least one product is required");
                return errors;
            }

            if (dto.Items.Any(x => x.CountedQty < 0))
                errors.Add("Counted quantity cannot be negative");

            if (dto.Items.GroupBy(x => x.ProductId).Any(g => g.Count() > 1))
                errors.Add("Duplicate products are not allowed");

            foreach (var item in dto.Items)
            {
                var stockLevel = await levelRepo
                    .GetStockLevelByWharehouseAndProduct(dto.WarehouseId, item.ProductId);

                if (stockLevel is null)
                    errors.Add($"Product {item.ProductId} has no stock record in this warehouse");
            }

            return errors;
        }
    }
}
