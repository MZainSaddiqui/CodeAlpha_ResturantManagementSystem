namespace ResturantManagementSystem.Model
{
    public class RestaurantTable
    {
        public int RestaurantTableId { get; set; }
        public string TableNumber { get; set; }
        public int Capacity { get; set; }
        public int TableId { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
