using Microsoft.EntityFrameworkCore;
using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.Repositories;
using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.EntityFramework
{
    public class EfOrderDal : GenericRepository<Order>, IOrderDal
    {
        private readonly SignalRContext _context;

        public EfOrderDal(SignalRContext context) : base(context)
        {
            _context = context;
        }

        public List<Order> GetOrdersWithStatus()
        {
            return _context.Orders
                .Include(order => order.OrderStatus)
                .Include(order => order.MenuTable)
                .ToList();
        }

        public Order GetOrderWithStatusByID(int id)
        {
            return _context.Orders
                .Include(order => order.OrderStatus)
                .Include(order => order.MenuTable)
                .FirstOrDefault(order => order.OrderID == id)!;
        }

        public int ActiveOrderCount()
        {
            return _context.Orders
                .Where(order => order.OrderStatusID != 4 && order.OrderStatusID != 5)
                .Count();
        }

        public decimal TodayTotalPrice()
        {
            return 0;
        }

        public decimal LastOrderPrice()
        {
            using var context = new SignalRContext();
            return context.Orders.OrderByDescending(x => x.OrderID).Take(1).Select(y => y.TotalPrice).FirstOrDefault();
        }

        public int TotalOrderCount()
        {
            using var context = new SignalRContext();
            return context.Orders.Count();
        }
    }
}
