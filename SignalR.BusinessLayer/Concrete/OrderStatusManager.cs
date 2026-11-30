using SignalR.BusinessLayer.Abstract;
using SignalR.DataAccessLayer.Abstract;
using SignalR.EntityLayer.Entities;

namespace SignalR.BusinessLayer.Concrete
{
    public class OrderStatusManager : IOrderStatusService
    {
        private readonly IOrderStatusDal _orderStatusDal;

        public OrderStatusManager(IOrderStatusDal orderStatusDal)
        {
            _orderStatusDal = orderStatusDal;
        }

        public List<OrderStatus> TGetOrderStatuses() => _orderStatusDal.GetOrderStatuses();
        public void TAdd(OrderStatus entity) => _orderStatusDal.Add(entity);
        public void TDelete(OrderStatus entity) => _orderStatusDal.Delete(entity);
        public OrderStatus TGetByID(int id) => _orderStatusDal.GetByID(id);
        public List<OrderStatus> TGetListAll() => _orderStatusDal.GetListAll();
        public void TUpdate(OrderStatus entity) => _orderStatusDal.Update(entity);
    }
}
