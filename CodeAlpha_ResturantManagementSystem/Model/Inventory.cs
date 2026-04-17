namespace ResturantManagementSystem.Model
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        public string IngredientName { get; set; }
        public double Quantity { get; set; }
        public string Unit { get; set; } // e.g., Kg, Litre, Grams
        public double ReorderLevel { get; set; } // Threshold for alert
    }
}
