using LogicStock.BLL.ModelDTOs.StockCountDTOs;

namespace LogicStock.BLL.ModelDTOs.StockCountDtos
{
    public class CreateStockCountDTO
    {
        public int WarehouseId { get; set; }
        public ICollection<CreateStockCountItemDTO> Items { get; set; }
        //public int PhysiaclQuantity { get; set; }
        public CountType CountType { get; set; }
    }
}
