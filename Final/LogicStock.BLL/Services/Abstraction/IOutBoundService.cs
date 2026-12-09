using LogicStock.BLL.ModelVM.MovmentDTOs;

namespace LogicStock.BLL.Services.Abstraction
{
    public  interface IOutBoundService
    {
        Task<List<string>> ValidateAsync(OutBoundDTO dto);
        Task<bool> IssueStockAsync(OutBoundDTO outbound);
    }
}
