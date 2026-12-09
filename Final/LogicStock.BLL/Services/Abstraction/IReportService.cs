

using LogicStock.BLL.ModelDTOs.ReportDTOs;
using LogicStock.BLL.ModelDTOs.ResponseDTOs;

namespace LogicStock.BLL.Services.Abstraction
{

    public interface IReportsService
    {
        Task<ResponseDTO<List<StockLevelReportDTO>>> GetStockLevelsReport(
            int? warehouseId, int? productId);

        Task<ResponseDTO<List<StockMovementReportDTO>>> GetStockMovementsReport(
            int? warehouseId,
            MovementType? movementType,
            DateTime? fromDate,
            DateTime? toDate);

        Task<ResponseDTO<List<LowStockReportDTO>>> GetLowStockReport(
            int? warehouseId, int? productId);

        Task<ResponseDTO<List<TransferReportDTO>>> GetTransfersReport(
            int? warehouseId,
            TransferStatus? status,
            DateTime? fromDate,
            DateTime? toDate);

        Task<ResponseDTO<List<AnnualStockCountReportDTO>>> GetAnnualStockCountReport(
            int warehouseId, int year);
    }

}
