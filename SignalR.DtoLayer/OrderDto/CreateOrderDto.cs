namespace SignalR.DtoLayer.OrderDto
{
    public class CreateOrderDto
    {
        public string TableNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public int? OrderStatusID { get; set; }
    }
}
