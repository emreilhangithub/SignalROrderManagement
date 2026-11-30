using SignalRWebUI.Dtos.OrderDtos;
using SignalRWebUI.Dtos.ProductDtos;

namespace SignalRWebUI.Models
{
    public class CreateOrderViewModel
    {
        public CreateOrdersDto Order { get; set; } = new();
        public List<CreateOrderDetailLineViewModel> OrderDetails { get; set; } = new();
        public List<ResultProductDto> Products { get; set; } = new();
        public string? CouponCode { get; set; }
    }

    public class CreateOrderDetailLineViewModel
    {
        public int OrderDetailID { get; set; }
        public int ProductID { get; set; }
        public int Count { get; set; } = 1;
    }
}
