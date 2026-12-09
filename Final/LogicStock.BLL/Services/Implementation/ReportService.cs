using LogicStock.BLL.ModelDTOs.ReportDTOs;
using LogicStock.BLL.ModelDTOs.ResponseDTOs;

public class ReportsService : IReportsService
{
    private readonly IRepository<StockLevel> stockLevelRepo;
    private readonly IRepository<StockMovement> stockMovementRepo;
    private readonly IRepository<StockTransferItem> transferItemRepo;
    private readonly IRepository<StockTransfer> transferRepo;
    private readonly IRepository<StockCountItem> stockCountItemRepo;
    private readonly IRepository<StockCount> stockCountRepo;

    public ReportsService(
        IRepository<StockLevel> stockLevelRepo,
        IRepository<StockMovement> stockMovementRepo,
        IRepository<StockTransferItem> transferItemRepo,
        IRepository<StockTransfer> transferRepo,
        IRepository<StockCountItem> stockCountItemRepo,
        IRepository<StockCount> stockCountRepo)
    {
        this.stockLevelRepo = stockLevelRepo;
        this.stockMovementRepo = stockMovementRepo;
        this.transferItemRepo = transferItemRepo;
        this.transferRepo = transferRepo;
        this.stockCountItemRepo = stockCountItemRepo;
        this.stockCountRepo = stockCountRepo;
    }


    // 1. Stock Levels Report
    public async Task<ResponseDTO<List<StockLevelReportDTO>>> GetStockLevelsReport(
        int? warehouseId, int? productId)
    {
        var stockLevels = await stockLevelRepo.GetAllAsync(
            x => x.Product,
            x => x.Warehouse
        );

        var report = stockLevels
            .Where(x => x.Product.IsActive)
            .ToList();

        if (warehouseId.HasValue)
        {
            report = report
                .Where(x => x.WarehouseId == warehouseId.Value)
                .ToList();
        }

        if (productId.HasValue)
        {
            report = report
                .Where(x => x.ProductId == productId.Value)
                .ToList();
        }

        var result = report.Select(x => new StockLevelReportDTO
        {
            ProductId = x.ProductId,
            ProductName = x.Product.Name,
            SKU = x.Product.SKU,
            WarehouseName = x.Warehouse.Name,
            Quantity = x.Quantity,
            Unit = x.Product.Unit,
            CostPrice = x.Product.CostPrice,
            TotalValue = x.Quantity * x.Product.CostPrice
        }).ToList();

        return new ResponseDTO<List<StockLevelReportDTO>>(
            true, new List<string>(), result);
    }


    // 2. Stock Movements Report
    public async Task<ResponseDTO<List<StockMovementReportDTO>>> GetStockMovementsReport(
        int? warehouseId,
        MovementType? movementType,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var movements = await stockMovementRepo.GetAllAsync(
            x => x.Product,
            x => x.Warehouse
        );

        var report = movements
            .Where(x => x.Product.IsActive)
            .ToList();

        if (warehouseId.HasValue)
        {
            report = report
                .Where(x => x.WarehouseId == warehouseId.Value)
                .ToList();
        }

        if (movementType.HasValue)
        {
            report = report
                .Where(x => x.MovementType == movementType.Value)
                .ToList();
        }

        if (fromDate.HasValue)
        {
            report = report
                .Where(x => x.CreatedAt.Date >= fromDate.Value.Date)
                .ToList();
        }

        if (toDate.HasValue)
        {
            report = report
                .Where(x => x.CreatedAt.Date <= toDate.Value.Date)
                .ToList();
        }

        var result = report.Select(x => new StockMovementReportDTO
        {
            MovementId = x.StockMovementId,
            ProductName = x.Product.Name,
            WarehouseName = x.Warehouse.Name,
            MovementType = x.MovementType,
            Quantity = x.Quantity,
            ReferenceNo = x.ReferenceNo,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy
        }).ToList();

        return new ResponseDTO<List<StockMovementReportDTO>>(
            true, new List<string>(), result);
    }


    // 3. Low Stock Report
    public async Task<ResponseDTO<List<LowStockReportDTO>>> GetLowStockReport(
        int? warehouseId, int? productId)
    {
        var stockLevels = await stockLevelRepo.GetAllAsync(
            x => x.Product,
            x => x.Warehouse
        );

        var report = stockLevels
            .Where(x =>
                x.Product.IsActive &&
                x.Quantity <= x.Product.MinStockLevel)
            .ToList();

        if (warehouseId.HasValue)
        {
            report = report
                .Where(x => x.WarehouseId == warehouseId.Value)
                .ToList();
        }

        if (productId.HasValue)
        {
            report = report
                .Where(x => x.ProductId == productId.Value)
                .ToList();
        }

        var result = report.Select(x => new LowStockReportDTO
        {
            ProductId = x.ProductId,
            ProductName = x.Product.Name,
            SKU = x.Product.SKU,
            WarehouseName = x.Warehouse.Name,
            CurrentQuantity = x.Quantity,
            MinStockLevel = x.Product.MinStockLevel,
            Unit = x.Product.Unit
        }).ToList();

        return new ResponseDTO<List<LowStockReportDTO>>(
            true, new List<string>(), result);
    }


    // 4. Transfers Report
    public async Task<ResponseDTO<List<TransferReportDTO>>> GetTransfersReport(
        int? warehouseId,
        TransferStatus? status,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var transferItems = await transferItemRepo.GetAllAsync(
            x => x.Product,
            x => x.StockTransfer
        );

        var transfers = await transferRepo.GetAllAsync(
            x => x.FromWarehouse,
            x => x.ToWarehouse
        );

        var report = transferItems
            .Where(x => x.Product.IsActive)
            .Join(
                transfers,
                item => item.TransferId,
                transfer => transfer.StockTransferId,
                (item, transfer) => new { item, transfer }
            )
            .ToList();

        if (warehouseId.HasValue)
        {
            report = report
                .Where(x =>
                    x.transfer.FromWarehouseId == warehouseId.Value ||
                    x.transfer.ToWarehouseId == warehouseId.Value)
                .ToList();
        }

        if (status.HasValue)
        {
            report = report
                .Where(x => x.transfer.Status == status.Value)
                .ToList();
        }

        if (fromDate.HasValue)
        {
            report = report
                .Where(x => x.transfer.CreatedAt.Date >= fromDate.Value.Date)
                .ToList();
        }

        if (toDate.HasValue)
        {
            report = report
                .Where(x => x.transfer.CreatedAt.Date <= toDate.Value.Date)
                .ToList();
        }

        var result = report.Select(x => new TransferReportDTO
        {
            TransferId = x.transfer.StockTransferId,
            FromWarehouse = x.transfer.FromWarehouse.Name,
            ToWarehouse = x.transfer.ToWarehouse.Name,
            ProductName = x.item.Product.Name,
            Quantity = x.item.Quantity,
            Status = x.transfer.Status,
            CreatedAt = x.transfer.CreatedAt,
            CompletedAt = x.transfer.CompletedAt
        }).ToList();

        return new ResponseDTO<List<TransferReportDTO>>(
            true, new List<string>(), result);
    }


    // 5. Annual Stock Count Report
    public async Task<ResponseDTO<List<AnnualStockCountReportDTO>>> GetAnnualStockCountReport(
        int warehouseId, int year)
    {
        var countItems = await stockCountItemRepo.GetAllAsync(
            x => x.Product,
            x => x.StockCount
        );

        var stockCounts = await stockCountRepo.GetAllAsync(
            x => x.Warehouse
        );

        var report = countItems
            .Where(x => x.Product.IsActive)
            .Join(
                stockCounts,
                item => item.CountId,
                count => count.StockCountId,
                (item, count) => new { item, count }
            )
            .ToList();

        report = report
            .Where(x => x.count.WarehouseId == warehouseId)
            .ToList();

        report = report
            .Where(x => x.count.CountType == CountType.Annual)
            .ToList();

        report = report
            .Where(x => x.count.CountDate.Year == year)
            .ToList();

        var result = report.Select(x => new AnnualStockCountReportDTO
        {
            CountId = x.count.StockCountId,
            WarehouseName = x.count.Warehouse.Name,
            CountDate = x.count.CountDate,
            ProductName = x.item.Product.Name,
            SystemQty = x.item.SystemQty,
            CountedQty = x.item.CountedQty,
            Difference = x.item.Difference,
            Value = x.item.Difference * x.item.Product.CostPrice,
            Status = x.count.Status
        }).ToList();

        return new ResponseDTO<List<AnnualStockCountReportDTO>>(
            true, new List<string>(), result);
    }
}