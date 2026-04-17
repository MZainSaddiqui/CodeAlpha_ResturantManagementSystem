namespace ResturantManagementSystem.Model
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        // Navigation Property: Ek category mein bohat si items ho sakti hain
        public virtual ICollection<MenuItem> MenuItem { get; set; }
    }
}
