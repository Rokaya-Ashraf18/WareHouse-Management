using LogicStock.BLL.ModelDTOs.ResponseDTOs;


namespace LogicStock.BLL.Services.Implementation
{
    public class DashboardService : IDashboardService
    {
        private readonly IRepository<StockMovement> movementRepo;
        private readonly IRepository<StockLevel> stockLevelRepo;
        private readonly IRepository<Warehouse> warehouseRepo;
        private readonly IRepository<StockTransfer> transferRepo;

        public DashboardService(
            IRepository<StockMovement> movementRepo,
            IRepository<StockLevel> stockLevelRepo,
            IRepository<Warehouse> warehouseRepo,
            IRepository<StockTransfer> transferRepo)
        {
            this.movementRepo = movementRepo;
            this.stockLevelRepo = stockLevelRepo;
            this.warehouseRepo = warehouseRepo;
            this.transferRepo = transferRepo;
        }

        public async Task<ResponseDTO<DashboardDTO>> GetDashboardData(int? warehouseId)
        {
            // Get all movements with related data
            var movements = await movementRepo.GetAllAsync(
                x => x.Product,
                x => x.Warehouse);

            // Apply warehouse filter
            var filteredMovements = movements.Where(x =>
                warehouseId == null || x.WarehouseId == warehouseId);

            // Recent Movements
            var recentMovementsDTOs = filteredMovements
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .Select(x => new RecentMovementDTO
                {
                    Reference = x.ReferenceNo,
                    ProductName = x.Product.Name,
                    WarehouseName = x.Warehouse.Name,

                    Change = x.MovementType switch
                    {
                        MovementType.Inbound => x.Quantity,
                        MovementType.TransferIn => x.Quantity,
                        MovementType.Outbound => -x.Quantity,
                        MovementType.TransferOut => -x.Quantity,
                        MovementType.Adjustment => x.Quantity,
                        _ => 0
                    }
                })
                .ToList();


            // Get all stock levels with related data
            var allStock = await stockLevelRepo.GetAllAsync(
                x => x.Product,
                x => x.Warehouse);

            // Apply warehouse filter
            var filteredStock = allStock.Where(x =>
                warehouseId == null || x.WarehouseId == warehouseId);


            // Active SKUs
            var activeSKUs = filteredStock
                .Where(x => x.Product.IsActive)
                .Select(x => x.ProductId)
                .Distinct()
                .Count();


            // Low Stock Items
            var lowStockItems = filteredStock
                .Where(x =>
                    x.Product.IsActive &&
                    x.Quantity <= x.Product.MinStockLevel)
                .ToList();

            var lowStockItemDTOs = lowStockItems
                .Select(x => new LowStockItemDTO
                {
                    ProductName = x.Product.Name,
                    WarehouseName = x.Warehouse.Name,
                    CurrentQuantity = x.Quantity,
                    MinimumQuantity = x.Product.MinStockLevel
                })
                .ToList();


            // Active Warehouses
            var allWarehouses = await warehouseRepo.GetAllAsync();

            var activeWarehouses = allWarehouses.Count(x =>
                x.IsActive &&
                (warehouseId == null || x.WarehouseId == warehouseId));


            // Pending Transfers
            var allTransfers = await transferRepo.GetAllAsync();

            var pendingTransfers = allTransfers.Count(x =>
                x.Status == TransferStatus.Pending &&
                (warehouseId == null ||
                 x.FromWarehouseId == warehouseId ||
                 x.ToWarehouseId == warehouseId));


            // Dashboard DTO
            var dashboardDTO = new DashboardDTO
            {
                ActiveWarehouses = activeWarehouses,
                ActiveSKUs = activeSKUs,
                LowStockItems = lowStockItemDTOs.Count,
                PendingTransfers = pendingTransfers,
                RecentMovements = recentMovementsDTOs,
                NeedsReorder = lowStockItemDTOs
            };

            return new ResponseDTO<DashboardDTO>(
                true,
                null,
                dashboardDTO);
        }
    }
}