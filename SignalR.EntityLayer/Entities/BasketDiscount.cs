namespace SignalR.EntityLayer.Entities
{
    public class BasketDiscount
    {
        public int BasketDiscountID { get; set; }
        public int MenuTableID { get; set; }
        public MenuTable MenuTable { get; set; }
        public int DiscountID { get; set; }
        public Discount Discount { get; set; }
        public string DiscountCode { get; set; } = string.Empty;
        public decimal DiscountAmount { get; set; }
        public DateTime AppliedDate { get; set; }
    }
}
