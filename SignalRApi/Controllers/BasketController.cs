using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SignalR.BusinessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DtoLayer.BasketDto;
using SignalR.EntityLayer.Entities;
using SignalRApi.Models;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService _basketService;
        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }
        [HttpGet]
        public IActionResult GetBasketByMenuTableID(int id)
        {
            var values = _basketService.TGetBasketByMenuTableNumber(id);
            return Ok(values);
        }
        [HttpGet("BasketListByMenuTableWithProductName")]
        public IActionResult BasketListByMenuTableWithProductName(int id)
        {
            using var context = new SignalRContext();
            var values = context.Baskets.Include(x => x.Product).Where(y => y.MenuTableID == id).Select(z => new ResultBasketListWithProducts
            {
                BasketID = z.BasketID,
                Count = z.Count,
                MenuTableID = z.MenuTableID,
                Price = z.Price,
                ProductID = z.ProductID,
                TotalPrice = z.TotalPrice,
                ProductName = z.Product.ProductName
            }).ToList();
            return Ok(values);
        }
        [HttpPost]
        public IActionResult CreateBasket(CreateBasketDto createBasketDto)
        {
            //Bahçe 01 --> 45
            using var context = new SignalRContext();
            _basketService.TAdd(new Basket()
            {
                ProductID = createBasketDto.ProductID,
                MenuTableID = createBasketDto.MenuTableID,
                Count = 1,
                Price = context.Products.Where(x => x.ProductID == createBasketDto.ProductID).Select(y => y.Price).FirstOrDefault(),
                TotalPrice = createBasketDto.TotalPrice
            });
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBasket(int id)
        {
            var value = _basketService.TGetByID(id);
            _basketService.TDelete(value);
            return Ok("Sepetteki Seçilen Ürün Silindi");
        }

        [HttpPost("CompleteOrder/{menuTableId}")]
        public async Task<IActionResult> CompleteOrder(int menuTableId)
        {
            await using var context = new SignalRContext();
            await using var transaction = await context.Database.BeginTransactionAsync();

            var table = await context.MenuTables.FirstOrDefaultAsync(item => item.MenuTableID == menuTableId);
            if (table == null)
            {
                return NotFound("Masa bulunamadı.");
            }

            var basketItems = await context.Baskets
                .Include(item => item.Product)
                .Where(item => item.MenuTableID == menuTableId)
                .ToListAsync();

            if (basketItems.Count == 0)
            {
                return BadRequest("Sepetinizde ürün bulunmuyor.");
            }

            var subtotal = basketItems.Sum(item => item.Product.Price * item.Count);
            var totalWithVat = Math.Round(subtotal * 1.10m, 2, MidpointRounding.AwayFromZero);
            var order = new Order
            {
                MenuTableID = menuTableId,
                OrderDate = DateTime.Now,
                OrderStatusID = 1,
                TotalPrice = totalWithVat
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            foreach (var basketItem in basketItems)
            {
                var lineTotal = Math.Round(basketItem.Product.Price * basketItem.Count, 2, MidpointRounding.AwayFromZero);
                context.OrderDetails.Add(new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = basketItem.ProductID,
                    Count = (int)basketItem.Count,
                    UnitPrice = basketItem.Product.Price,
                    TotalPrice = lineTotal
                });
            }

            context.Baskets.RemoveRange(basketItems);
            table.Status = true;
            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new { orderID = order.OrderID, totalPrice = totalWithVat });
        }
    }
}
