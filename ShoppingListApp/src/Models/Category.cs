namespace ShoppingListApp.Models
{
    public class Category
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString("N");
        public string Name { get; set; } = string.Empty;
    }
}
