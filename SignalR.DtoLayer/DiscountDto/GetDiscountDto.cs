namespace SignalR.DtoLayer.DiscountDto
{
    public class GetDiscountDto
    {
        public int DiscountID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool Status { get; set; }
        public string? Code { get; set; }
        public string? DiscountType { get; set; }
        public decimal? CouponAmount { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? MinimumCartAmount { get; set; }
        public int? UsageLimit { get; set; }
        public int? ProductID { get; set; }
        public int? CategoryID { get; set; }
    }
}
