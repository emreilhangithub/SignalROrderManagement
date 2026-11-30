using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.Abstract
{
    public interface IOrderDetailDal : IGenericDal<OrderDetail>
    {
        List<OrderDetail> GetOrderDetailsWithProduct();
        List<OrderDetail> GetOrderDetailsByOrderID(int orderId);
    }
}
