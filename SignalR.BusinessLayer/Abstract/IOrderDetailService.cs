using SignalR.EntityLayer.Entities;

namespace SignalR.BusinessLayer.Abstract
{
    public interface IOrderDetailService : IGenericService<OrderDetail>
    {
        List<OrderDetail> TGetOrderDetailsWithProduct();
        List<OrderDetail> TGetOrderDetailsByOrderID(int orderId);
    }
}
