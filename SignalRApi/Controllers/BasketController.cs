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
            using var context = new SignalRContext();
            var product = context.Products.FirstOrDefault(x => x.ProductID == createBasketDto.ProductID);
            if (product == null) return NotFound("Ürün bulunamadı.");
            var basket = context.Baskets.FirstOrDefault(x => x.ProductID == createBasketDto.ProductID && x.MenuTableID == createBasketDto.MenuTableID);
            if (basket == null)
            {
                basket = new Basket { ProductID = product.ProductID, MenuTableID = createBasketDto.MenuTableID, Count = 1, Price = product.Price, TotalPrice = product.Price };
                context.Baskets.Add(basket);
            }
            else { basket.Count++; basket.Price = product.Price; basket.TotalPrice = basket.Price * basket.Count; }
            var appliedDiscount = context.BasketDiscounts.FirstOrDefault(x => x.MenuTableID == createBasketDto.MenuTableID);
            if (appliedDiscount != null) context.BasketDiscounts.Remove(appliedDiscount);
            context.SaveChanges();
            return Ok();
        }

        [HttpPatch("{id}/count")]
        public IActionResult UpdateBasketCount(int id, [FromBody] UpdateBasketCountRequest request)
        {
            using var context = new SignalRContext();
            var basket = context.Baskets.FirstOrDefault(x => x.BasketID == id);
            if (basket == null) return NotFound();
            var menuTableId = basket.MenuTableID;
            basket.Count += request.Change;
            if (basket.Count <= 0) context.Baskets.Remove(basket);
            else basket.TotalPrice = basket.Price * basket.Count;
            var appliedDiscount = context.BasketDiscounts.FirstOrDefault(x => x.MenuTableID == menuTableId);
            if (appliedDiscount != null) context.BasketDiscounts.Remove(appliedDiscount);
            context.SaveChanges();
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBasket(int id)
        {
            var value = _basketService.TGetByID(id);
            using var context = new SignalRContext();
            var appliedDiscount = context.BasketDiscounts.FirstOrDefault(x => x.MenuTableID == value.MenuTableID);
            if (appliedDiscount != null) context.BasketDiscounts.Remove(appliedDiscount);
            _basketService.TDelete(value);
            context.SaveChanges();
            return Ok("Sepetteki Seçilen Ürün Silindi");
        }

        [HttpPost("ApplyDiscount/{menuTableId}")]
        public async Task<IActionResult> ApplyDiscount(int menuTableId, [FromBody] ApplyDiscountRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Code)) return BadRequest("Kupon kodu giriniz.");
            await using var context = new SignalRContext();
            var discount = await context.Discounts.Include(x => x.Product).Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Status && x.Code == request.Code.Trim());
            if (discount == null || (discount.StartDate.HasValue && discount.StartDate > DateTime.Now) ||
                (discount.EndDate.HasValue && discount.EndDate < DateTime.Now) ||
                (discount.UsageLimit.HasValue && discount.UsedCount >= discount.UsageLimit))
                return BadRequest("Kupon geçersiz veya süresi dolmuş.");

            var items = await context.Baskets.Include(x => x.Product).ThenInclude(x => x.Category)
                .Where(x => x.MenuTableID == menuTableId).ToListAsync();
            var subtotal = items.Sum(x => x.Product.Price * x.Count);
            var minimumCartAmount = discount.MinimumCartAmount ?? 0m;
            if (subtotal < minimumCartAmount)
                return BadRequest($"Bu kupon için minimum sepet tutarı {minimumCartAmount:N2} ₺ olmalıdır. Mevcut sepet tutarınız {subtotal:N2} ₺.");
            var eligible = items.Where(x => (!discount.ProductID.HasValue || x.ProductID == discount.ProductID) &&
                (!discount.CategoryID.HasValue || x.Product.CategoryID == discount.CategoryID)).Sum(x => x.Product.Price * x.Count);
            if ((discount.ProductID.HasValue || discount.CategoryID.HasValue) && eligible <= 0)
            {
                var target = discount.ProductID.HasValue
                    ? $"'{discount.Product?.ProductName ?? "seçili ürün"}' ürününü"
                    : $"'{discount.Category?.CategoryName ?? "seçili kategori"}' kategorisinden bir ürün"
                    ;
                return BadRequest($"Bu kuponu kullanabilmek için {target} sepetinize eklemelisiniz. Ürün sepette olmadığı için indirim uygulanamadı.");
            }
            var amount = discount.DiscountType?.Equals("Fixed", StringComparison.OrdinalIgnoreCase) == true
                ? Math.Min(discount.CouponAmount ?? 0, eligible)
                : eligible * (discount.CouponAmount ?? 0) / 100m;
            var existing = await context.BasketDiscounts.Where(x => x.MenuTableID == menuTableId).ToListAsync();
            if (existing.Count > 0) context.BasketDiscounts.RemoveRange(existing);
            context.BasketDiscounts.Add(new BasketDiscount { MenuTableID = menuTableId, DiscountID = discount.DiscountID,
                DiscountCode = discount.Code!, DiscountAmount = Math.Round(amount, 2), AppliedDate = DateTime.Now });
            await context.SaveChangesAsync();
            return Ok(new { discountAmount = Math.Round(amount, 2), code = discount.Code });
        }

        [HttpGet("DiscountSummary/{menuTableId}")]
        public async Task<IActionResult> DiscountSummary(int menuTableId)
        {
            await using var context = new SignalRContext();
            var value = await context.BasketDiscounts.Where(x => x.MenuTableID == menuTableId)
                .OrderByDescending(x => x.BasketDiscountID)
                .Select(x => new { x.DiscountCode, x.DiscountAmount }).FirstOrDefaultAsync();
            return Ok(value ?? new { DiscountCode = (string?)null, DiscountAmount = 0m });
        }

        [HttpDelete("Discount/{menuTableId}")]
        public async Task<IActionResult> RemoveDiscount(int menuTableId)
        {
            await using var context = new SignalRContext();
            var applied = await context.BasketDiscounts.FirstOrDefaultAsync(x => x.MenuTableID == menuTableId);
            if (applied != null)
            {
                context.BasketDiscounts.Remove(applied);
                await context.SaveChangesAsync();
            }
            return Ok();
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
                .Include(item => item.Product).ThenInclude(item => item.Category)
                .Where(item => item.MenuTableID == menuTableId)
                .ToListAsync();

            if (basketItems.Count == 0)
            {
                return BadRequest("Sepetinizde ürün bulunmuyor.");
            }

            var subtotal = basketItems.Sum(item => item.Product.Price * item.Count);
            var applied = await context.BasketDiscounts.Include(x => x.Discount)
                .Where(x => x.MenuTableID == menuTableId)
                .OrderByDescending(x => x.BasketDiscountID)
                .FirstOrDefaultAsync();
            var discountAmount = applied?.DiscountAmount ?? 0m;
            var eligibleSubtotal = applied?.Discount == null ? subtotal : basketItems
                .Where(x => (!applied.Discount.ProductID.HasValue || x.ProductID == applied.Discount.ProductID) &&
                    (!applied.Discount.CategoryID.HasValue || x.Product.CategoryID == applied.Discount.CategoryID))
                .Sum(x => x.Product.Price * x.Count);
            var discountedSubtotal = Math.Max(0, subtotal - discountAmount);
            var vatAmount = Math.Round(discountedSubtotal * 0.10m, 2, MidpointRounding.AwayFromZero);
            var totalWithVat = discountedSubtotal + vatAmount;
            var order = new Order
            {
                MenuTableID = menuTableId,
                OrderDate = DateTime.Now,
                OrderStatusID = 1,
                SubTotal = subtotal, DiscountID = applied?.DiscountID, DiscountCode = applied?.DiscountCode,
                DiscountAmount = discountAmount, VatRate = 10, VatAmount = vatAmount, TotalPrice = totalWithVat
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            foreach (var basketItem in basketItems)
            {
                var gross = Math.Round(basketItem.Product.Price * basketItem.Count, 2);
                var eligibleLine = applied?.Discount == null ||
                    ((!applied.Discount.ProductID.HasValue || basketItem.ProductID == applied.Discount.ProductID) &&
                     (!applied.Discount.CategoryID.HasValue || basketItem.Product.CategoryID == applied.Discount.CategoryID));
                var lineDiscount = !eligibleLine || eligibleSubtotal == 0 ? 0 : Math.Round(discountAmount * gross / eligibleSubtotal, 2);
                context.OrderDetails.Add(new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = basketItem.ProductID,
                    Count = (int)basketItem.Count,
                    UnitPrice = basketItem.Product.Price, GrossTotalPrice = gross,
                    DiscountAmount = lineDiscount, TotalPrice = gross - lineDiscount
                });
            }

            context.Baskets.RemoveRange(basketItems);
            if (applied != null) { context.BasketDiscounts.Remove(applied); applied.Discount.UsedCount++; }
            table.Status = true;
            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new { orderID = order.OrderID, totalPrice = totalWithVat });
        }
    }

    public class ApplyDiscountRequest { public string Code { get; set; } = string.Empty; }
    public class UpdateBasketCountRequest { public decimal Change { get; set; } }
}
