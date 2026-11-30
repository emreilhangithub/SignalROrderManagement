using SignalRWebUI.Dtos.OrderDetailDtos;
using SignalRWebUI.Dtos.OrderDtos;

namespace SignalRWebUI.Models
{
    public class OrderDetailsViewModel
    {
        public ResultOrdersDto Order { get; set; } = new();
        public List<ResultOrderDetailsDto> OrderDetails { get; set; } = new();
    }
}
