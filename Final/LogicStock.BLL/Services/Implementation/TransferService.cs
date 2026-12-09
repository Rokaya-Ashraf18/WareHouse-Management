
namespace LogicStock.BLL.Services.Implementation
{
    public class TransferService : ITransferService
    {
       
        private readonly IRepository<Warehouse> wharehouseRepo;
        private readonly IRepository<StockTransfer> tarnsferRepo;
        private readonly IStockLevelRepo stockLevelRepo;
        private readonly IRepository<Product> productRepo;
        private readonly IRepository<StockLevel> level;
        private readonly IRepository<StockMovement> stockMovementRepo;
        private readonly AppDbContext context;

        public TransferService(IRepository<Warehouse> wharehouseRepo, IRepository<StockTransfer> tarnsferRepo, IStockLevelRepo stockLevelRepo, IRepository<Product> productRepo, AppDbContext context, IRepository<StockLevel> level, IRepository<StockMovement> stockMovementRepo)
        {
            this.wharehouseRepo = wharehouseRepo;
            this.tarnsferRepo = tarnsferRepo;
            this.stockLevelRepo = stockLevelRepo;
            this.productRepo = productRepo;
            this.context = context;
            this.level = level;
            this.stockMovementRepo = stockMovementRepo;
        }

        public async Task<List<string>> ValidateAsync(TransferDTO dto)
        {
          
            var errors = new List<string>();
            if (dto is null)
            {
                errors.Add("Transfer data is required");
                return errors;
            }
            // Validate Quantity
            if (dto.Quantity <= 0)
                errors.Add("Quantity must be greater than zero");

            // Validate Warehouses
            var fromWarehouse = await wharehouseRepo
                .GetByIdAsync(dto.FromWarehouseId);

            if (fromWarehouse is null)
                errors.Add("From Warehouse Not Valid");

            var toWarehouse = await wharehouseRepo
                .GetByIdAsync(dto.ToWarehouseId);

            if (toWarehouse is null)
                errors.Add("To Warehouse Not Valid");

            // Compare Warehouse IDs
            if (dto.FromWarehouseId == dto.ToWarehouseId)
                errors.Add("Cannot transfer to the same warehouse");

            // Validate Product
            var product = await productRepo.GetByIdAsync(dto.ProductId);

            if (product is null)
                errors.Add("Product Not Valid");

            // Validate Source Stock
            if (fromWarehouse is not null && product is not null)
            {
                var sourceStock = await stockLevelRepo
                    .GetStockLevelByWharehouseAndProduct(
                        dto.FromWarehouseId,
                        dto.ProductId);

                if (sourceStock is null)
                    errors.Add("Product does not exist in source warehouse");

                else if (dto.Quantity > 0 && sourceStock.Quantity < dto.Quantity)
                    errors.Add("Quantity Not Available");
            }

            return errors;
        }
        public  async Task<bool> CreateTransferAsync(TransferDTO dto)
        {
            if (dto is null)
                return false;
            var errors = await ValidateAsync(dto);
            if (errors.Count > 0)
                return false;

            StockTransfer stockTransfer = new StockTransfer()
            {
                FromWarehouseId = dto.FromWarehouseId,
                ToWarehouseId = dto.ToWarehouseId,
                Status = TransferStatus.Pending,
                CreatedAt = DateTime.Now,
                Items = new List<StockTransferItem> {
                 new StockTransferItem
                    {
                        ProductId = dto.ProductId,
                        Quantity = dto.Quantity
                    }
                }
            };
            await tarnsferRepo.AddAsync(stockTransfer);
            await tarnsferRepo.SaveAsync();
            return
                true;

        }
      
           public async Task<bool> ApproveTransferAsync(int transferId)
           {
                var transfer = await tarnsferRepo.GetByIdAsync(transferId);

                if (transfer is null)
                    return false;

                if (transfer.Status != TransferStatus.Pending)
                    return false;

                transfer.Status = TransferStatus.Approved;

                await tarnsferRepo.Update(transferId, transfer);
                await tarnsferRepo.SaveAsync();
                return true;
           }
        

        public async Task<bool> CancelTransferAsync(int transferId)
        {
            var transfer = await tarnsferRepo.GetByIdAsync(transferId);
            if (transfer is null)
                return false;
            if (transfer.Status != TransferStatus.Pending &&
                transfer.Status != TransferStatus.Approved)
                return false;
            transfer.Status = TransferStatus.Cancelled;
           await tarnsferRepo.Update(transferId, transfer);
            await tarnsferRepo.SaveAsync();
            return true;
        }

        public async Task<bool> CompleteTransferAsync(int transferId)
        {

            await using var transaction =
               await context.Database.BeginTransactionAsync(
                   IsolationLevel.Serializable);
            var transfer = await tarnsferRepo.GetByIdAsync(transferId,t=>t.Items);

            if (transfer is null)
                return false;

            if (transfer.Status != TransferStatus.Approved)
                return false;

            if (transfer.Items is null || !transfer.Items.Any())
                return false;  

            try
            {
                foreach (var item in transfer.Items)
                {
                    var sourceStock = await stockLevelRepo
                        .GetStockLevelByWharehouseAndProduct(
                            transfer.FromWarehouseId,
                            item.ProductId);

                    var destinationStock = await stockLevelRepo
                        .GetStockLevelByWharehouseAndProduct(
                            transfer.ToWarehouseId,
                            item.ProductId);

                    // Check source stock and available quantity
                    if (sourceStock is null ||
                        sourceStock.Quantity < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    // Deduct from source
                    sourceStock.Quantity -= item.Quantity;

                    await level.Update(
                        sourceStock.StockLevelId,
                        sourceStock);

                    // Add to destination
                    if (destinationStock is null)
                    {
                        destinationStock = new StockLevel
                        {
                            WarehouseId = transfer.ToWarehouseId,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity
                        };

                        await level.AddAsync(destinationStock);
                    }
                    else
                    {
                        destinationStock.Quantity += item.Quantity;

                        await level.Update(
                            destinationStock.StockLevelId,
                            destinationStock);
                    }

                    // Record Transfer In
                    await stockMovementRepo.AddAsync(new StockMovement
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        WarehouseId = transfer.ToWarehouseId,
                        MovementType = MovementType.TransferIn,
                        CreatedAt = DateTime.UtcNow
                    });

                    // Record Transfer Out
                    await stockMovementRepo.AddAsync(new StockMovement
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        WarehouseId = transfer.FromWarehouseId,
                        MovementType = MovementType.TransferOut,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                transfer.Status = TransferStatus.Completed;
                transfer.CompletedAt = DateTime.UtcNow;

                await tarnsferRepo.Update(transferId, transfer);

                await tarnsferRepo.SaveAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}
