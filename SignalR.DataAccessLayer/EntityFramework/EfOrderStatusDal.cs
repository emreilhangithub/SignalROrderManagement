using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.Repositories;
using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.EntityFramework
{
    public class EfOrderStatusDal : GenericRepository<OrderStatus>, IOrderStatusDal
    {
        private readonly SignalRContext _context;

        public EfOrderStatusDal(SignalRContext context) : base(context)
        {
            _context = context;
        }

        public List<OrderStatus> GetOrderStatuses()
        {
            return _context.OrderStatuses
                .OrderBy(orderStatus => orderStatus.OrderStatusID)
                .ToList();
        }
    }
}
