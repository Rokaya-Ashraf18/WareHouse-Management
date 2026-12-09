using LogicStock.BLL.ModelDTOs.ResponseDTOs;
using LogicStock.BLL.ModelDTOs.StockCountDtos;
using LogicStock.BLL.ModelDTOs.StockCountDTOs;

namespace LogicStock.BLL.Services.Abstraction
{
    public  interface IStockCountService
    {
        Task<ResponseDTO<StockCount>> CreateCount(CreateStockCountDTO dto);
        Task<ResponseDTO<List<StockCountItem>>> ApproveCount(int stockCountId);
        Task<ResponseDTO<List<StockMovement>>> CompletStockCount(int stockCountId);
         Task<ResponseDTO<StockCount>> CancelStockCount(int stockCountId);
        Task<List<string>> ValidatCount(CreateStockCountDTO dto);

    }
}
