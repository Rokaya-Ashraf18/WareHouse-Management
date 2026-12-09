namespace LogicStock.BLL.Services.Abstraction
{
    public interface ITransferService
    {
        Task<List<string>> ValidateAsync(TransferDTO dto);

        Task<bool> CreateTransferAsync(TransferDTO dto);

        Task<bool> ApproveTransferAsync(int transferId);

        Task<bool> CompleteTransferAsync(int transferId);

        Task<bool> CancelTransferAsync(int transferId);
    }
}
