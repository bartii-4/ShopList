namespace shoppingList.Models
{
    public class ShoppingList
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Category> Categories { get; set; } = new();
    }
}
