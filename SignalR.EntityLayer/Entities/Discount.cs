namespace SignalR.EntityLayer.Entities
{
    public class Discount
    {
        public int DiscountID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool Status { get; set; }

        // Kupon alanları. Mevcut kampanya/banner alanları geriye dönük uyumluluk
        // için korunur; kupon olarak kullanılmayan kayıtlarda bu alanlar boş kalır.
        public string? Code { get; set; }
        public string? DiscountType { get; set; }
        public decimal? CouponAmount { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? MinimumCartAmount { get; set; }
        public int? UsageLimit { get; set; }
        public int UsedCount { get; set; }
        public int? ProductID { get; set; }
        public Product? Product { get; set; }
        public int? CategoryID { get; set; }
        public Category? Category { get; set; }

        public List<Order> Orders { get; set; } = new();
        public List<BasketDiscount> BasketDiscounts { get; set; } = new();
    }
}
