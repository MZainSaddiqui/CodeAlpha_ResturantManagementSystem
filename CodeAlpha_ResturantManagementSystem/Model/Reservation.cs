namespace ResturantManagementSystem.Model
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public DateTime ReservationTime { get; set; }
        public int NumberOfPeople { get; set; }
        public int TableId { get; set; }
        public virtual RestaurantTable Table { get; set; }
    }
}
