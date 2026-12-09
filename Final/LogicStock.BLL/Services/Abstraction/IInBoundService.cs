using LogicStock.BLL.DTOs.BoundVM;

namespace LogicStock.BLL.Services.Abstraction
{
    public interface IInBoundSrvice
    {
        Task<List<string>> ValidateAsync(InBoundDTO dto);
        Task<bool> ReceiveStockAsync(InBoundDTO inbound);
    }
}
