using LogicStock.DAL.Context;
using LogicStock.DAL.Entities;
using LogicStock.DAL.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Repositories.Implementation
{
    public class StockLevelRepo : IStockLevelRepo
    {
        private readonly AppDbContext db;

        public StockLevelRepo(AppDbContext db)
        {
            this.db= db;
        }
        public async Task<StockLevel?> GetStockLevelByWharehouseAndProduct(int wharehouseId, int productId)
        {

             var result = await db.StockLevels.SingleAsync(x => (x.ProductId == productId && x.WarehouseId == wharehouseId));
            return result;
        }
    }
}
