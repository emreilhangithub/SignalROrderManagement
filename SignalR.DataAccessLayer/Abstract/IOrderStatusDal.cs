using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.Abstract
{
    public interface IOrderStatusDal : IGenericDal<OrderStatus>
    {
        List<OrderStatus> GetOrderStatuses();
    }
}
