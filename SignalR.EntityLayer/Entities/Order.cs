using System.ComponentModel.DataAnnotations.Schema;

namespace SignalR.EntityLayer.Entities
{
    public class Order
    {
        public int OrderID { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime OrderDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalPrice { get; set; }
        public int? DiscountID { get; set; }
        public Discount? Discount { get; set; }
        public string? DiscountCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatRate { get; set; }
        public decimal VatAmount { get; set; }
        public int MenuTableID { get; set; }
        public MenuTable MenuTable { get; set; }
        public int? OrderStatusID { get; set; }
        public OrderStatus? OrderStatus { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
}
