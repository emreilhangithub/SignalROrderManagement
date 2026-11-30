namespace SignalR.DtoLayer.OrderDto
{
    public class ResultOrderDto
    {
        public int OrderID { get; set; }
        public int MenuTableID { get; set; }
        public string MenuTableName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public int? OrderStatusID { get; set; }
        public string OrderStatusName { get; set; } = string.Empty;
    }
}
