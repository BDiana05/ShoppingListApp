namespace ShoppingListApp.Models
{
    public class Item
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString("N");
        public string Name { get; set; } = string.Empty;
        public double Quantity { get; set; } = 1;
        public string Unit { get; set; } = "шт";
        public bool IsDone { get; set; } = false;
    }
}
