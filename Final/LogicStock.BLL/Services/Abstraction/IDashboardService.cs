using LogicStock.BLL.ModelDTOs.ResponseDTOs;

public interface IDashboardService
{
    Task<ResponseDTO<DashboardDTO>> GetDashboardData(int? warehouseId);
}
