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
    }
}
