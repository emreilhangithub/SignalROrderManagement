namespace SignalR.EntityLayer.Entities
{
    public class MenuTable
    {
        public int MenuTableID { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public bool Status { get; set; }
        public List<Basket> Baskets { get; set; }
        public List<Order> Orders { get; set; } = new();
        public List<BasketDiscount> BasketDiscounts { get; set; } = new();
    }
}
