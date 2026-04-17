namespace ResturantManagementSystem.Model
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public int TableId { get; set; }
        public virtual RestaurantTable Table { get; set; }
        // Ek order mein multiple items ho sakti hain
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
