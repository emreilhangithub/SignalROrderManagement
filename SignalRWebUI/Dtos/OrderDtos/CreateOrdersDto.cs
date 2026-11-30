namespace SignalRWebUI.Dtos.OrderDtos
{
    public class CreateOrdersDto
    {
        public int MenuTableID { get; set; }
        public int? OrderStatusID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
