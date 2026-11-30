namespace SignalRWebUI.Dtos.OrderDtos
{
    public class ResultOrdersDto
    {
        public int OrderID { get; set; }
        public int MenuTableID { get; set; }
        public string MenuTableName { get; set; } = string.Empty;
        public int? OrderStatusID { get; set; }
        public string OrderStatusName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal SubTotal { get; set; }
        public int? DiscountID { get; set; }
        public string? DiscountCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatRate { get; set; }
        public decimal VatAmount { get; set; }
    }
}
