using Microsoft.EntityFrameworkCore;
using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.Repositories;
using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.EntityFramework
{
    public class EfOrderDetailDal : GenericRepository<OrderDetail>, IOrderDetailDal
    {
        private readonly SignalRContext _context;

        public EfOrderDetailDal(SignalRContext context) : base(context)
        {
            _context = context;
        }

        public List<OrderDetail> GetOrderDetailsWithProduct()
        {
            return _context.OrderDetails
                .Include(orderDetail => orderDetail.Product)
                .ToList();
        }

        public List<OrderDetail> GetOrderDetailsByOrderID(int orderId)
        {
            return _context.OrderDetails
                .Include(orderDetail => orderDetail.Product)
                .Where(orderDetail => orderDetail.OrderID == orderId)
                .ToList();
        }
    }
}
