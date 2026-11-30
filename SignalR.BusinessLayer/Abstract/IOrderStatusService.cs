using SignalR.EntityLayer.Entities;

namespace SignalR.BusinessLayer.Abstract
{
    public interface IOrderStatusService : IGenericService<OrderStatus>
    {
        List<OrderStatus> TGetOrderStatuses();
    }
}
