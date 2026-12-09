using LogicStock.BLL.ModelDTOs.ResponseDTOs;

namespace LogicStock.BLL.Services.Interfaces
{
    public interface ISupplierService
    {
        Task<ResponseDTO<List<SupplierDTO>>> GetAllSuppliers();

        Task<ResponseDTO<SupplierDTO>> GetSupplierById(int id);

        Task<ResponseDTO<SupplierDTO>> CreateSupplier(CreateSupplierDTO dto);

        Task<ResponseDTO<SupplierDTO>> UpdateSupplier(int id, UpdateSupplierDTO dto);

        Task<ResponseDTO<List<SupplierDTO>>> GetActiveSuppliers();
    }
}