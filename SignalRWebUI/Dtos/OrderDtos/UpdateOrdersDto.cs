namespace SignalRWebUI.Dtos.OrderDtos
{
    public class UpdateOrdersDto
    {
        public int OrderID { get; set; }
        public int MenuTableID { get; set; }
        public int? OrderStatusID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
