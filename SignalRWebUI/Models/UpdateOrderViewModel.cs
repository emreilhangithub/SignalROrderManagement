using SignalRWebUI.Dtos.OrderDetailDtos;
using SignalRWebUI.Dtos.OrderDtos;
using SignalRWebUI.Dtos.ProductDtos;

namespace SignalRWebUI.Models
{
    public class UpdateOrderViewModel
    {
        public UpdateOrdersDto Order { get; set; } = new();
        public List<CreateOrderDetailLineViewModel> OrderDetails { get; set; } = new();
        public List<ResultProductDto> Products { get; set; } = new();
        public string? CouponCode { get; set; }
    }
}
