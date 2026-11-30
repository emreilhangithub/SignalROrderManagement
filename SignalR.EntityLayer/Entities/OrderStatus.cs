using System.ComponentModel.DataAnnotations;

namespace SignalR.EntityLayer.Entities
{
    public class OrderStatus
    {
        public int OrderStatusID { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public List<Order> Orders { get; set; } = new();
    }
}
