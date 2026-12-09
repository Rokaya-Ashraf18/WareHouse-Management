

using LogicStock.BLL.ModelDTOs.ResponseDTOs;

namespace LogicStock.BLL.Services.Implementation
{
    public class DashboardService : IDashboardService
    {
        private readonly IRepository<StockMovement> movmentRepo;
        private readonly IRepository<StockLevel> stockLevelRepo;
        private readonly IRepository<Warehouse> WarehouseRepo;
        public DashboardService(IRepository<StockMovement> movmentRepo, IRepository<StockLevel> stockLevelRepo, IRepository<Warehouse> WarehouseRepo)
        {
            this.movmentRepo = movmentRepo;
            this.stockLevelRepo = stockLevelRepo;
            this.WarehouseRepo = WarehouseRepo;
        }

        //private readonly  IProductService productService;
        //private readonly IWarehouseService warehouseService;



        public async Task<ResponseDTO<DashboardDTO>> GetDashboardData(int? warehouseId)
        {
            var movments =await  movmentRepo.GetAllAsync(x => x.Product, w => w.Warehouse);
            var recentMovmentsDTOs = (List<RecentMovementDTO>)movments.OrderBy(x => x.CreatedAt).Select(x => new
            {
                Reference = x.ReferenceNo,
                ProductName = x.Product.Name,
                WarehouseName = x.Warehouse.Name,
                Change = x.Quantity
            }).Take(5);

            var allStock = await stockLevelRepo.GetAllAsync(p => p.Product, w => w.Warehouse);
            var minStockProduct =  allStock.Where(p => p.Quantity <= p.Product.MinStockLevel)
                .Select(x=>new
                {
                    ProductName=x.Product.Name,
                    WarehouseName=x.Warehouse.Name,
                    CurrentQuantity=x.Quantity,
                    MinimumQuantity=x.Product.MinStockLevel
                });


              var lowStockItemDTOs = (List<LowStockItemDTO>)minStockProduct;

            var allwarehouses = await WarehouseRepo.GetAllAsync();
            var allwarehouses




        }
    }
}
