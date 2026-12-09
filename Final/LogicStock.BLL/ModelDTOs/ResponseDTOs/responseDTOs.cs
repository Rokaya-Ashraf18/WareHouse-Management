namespace LogicStock.BLL.ModelDTOs.ResponseDTOs
{
    public record ResponseDTO<T>(bool IsSuccess, List<string>? Message, T? Data);

}
