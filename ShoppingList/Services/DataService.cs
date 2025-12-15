using System.Text.Json;
using shoppingList.Models;

namespace shoppingList.Services
{
    public class DataService
    {
        private string _filePath;
        private List<ShoppingList> _lists = new();

        public DataService()
        {
            _filePath = Path.Combine(FileSystem.AppDataDirectory, "shopping_lists.json");
            LoadData();
        }

        public List<ShoppingList> GetAllLists()
        {
            return _lists;
        }

        public ShoppingList GetList(int id)
        {
            return _lists.FirstOrDefault(l => l.Id == id);
        }

        public void CreateList(string name)
        {
            var newList = new ShoppingList
            {
                Id = _lists.Count > 0 ? _lists.Max(l => l.Id) + 1 : 1,
                Name = name
            };
            _lists.Add(newList);
            SaveData();
        }

        public void DeleteList(int id)
        {
            _lists.RemoveAll(l => l.Id == id);
            SaveData();
        }

        public void AddCategory(int listId, string categoryName)
        {
            var list = GetList(listId);
            if (list != null)
            {
                var newCategory = new Category
                {
                    Id = list.Categories.Count > 0 ? list.Categories.Max(c => c.Id) + 1 : 1,
                    Name = categoryName
                };
                list.Categories.Add(newCategory);
                SaveData();
            }
        }

        public void AddProduct(int listId, int categoryId, string name, int amount)
        {
            var list = GetList(listId);
            if (list != null)
            {
                var category = list.Categories.FirstOrDefault(c => c.Id == categoryId);
                if (category != null)
                {
                    var newProduct = new Product
                    {
                        Id = category.Products.Count > 0 ? category.Products.Max(p => p.Id) + 1 : 1,
                        Name = name,
                        Amount = amount,
                        Bought = false,
                        Optional = false
                    };
                    category.Products.Add(newProduct);
                    SaveData();
                }
            }
        }

        public void UpdateProductBought(int listId, int categoryId, int productId)
        {
            var list = GetList(listId);
            if (list != null)
            {
                var category = list.Categories.FirstOrDefault(c => c.Id == categoryId);
                if (category != null)
                {
                    var product = category.Products.FirstOrDefault(p => p.Id == productId);
                    if (product != null)
                    {
                        product.Bought = !product.Bought;
                        SaveData();
                    }
                }
            }
        }

        public void UpdateProductOptional(int listId, int categoryId, int productId)
        {
            var list = GetList(listId);
            if (list != null)
            {
                var category = list.Categories.FirstOrDefault(c => c.Id == categoryId);
                if (category != null)
                {
                    var product = category.Products.FirstOrDefault(p => p.Id == productId);
                    if (product != null)
                    {
                        product.Optional = !product.Optional;
                        SaveData();
                    }
                }
            }
        }

        public void UpdateProductAmount(int listId, int categoryId, int productId, int newAmount)
        {
            var list = GetList(listId);
            if (list != null)
            {
                var category = list.Categories.FirstOrDefault(c => c.Id == categoryId);
                if (category != null)
                {
                    var product = category.Products.FirstOrDefault(p => p.Id == productId);
                    if (product != null && newAmount > 0)
                    {
                        product.Amount = newAmount;
                        SaveData();
                    }
                }
            }
        }

        public List<(string CategoryName, List<Product>)> GetShoppingList(int listId)
        {
            var list = GetList(listId);
            if (list == null) return new();

            var result = new List<(string, List<Product>)>();

            foreach (var category in list.Categories)
            {
                var notBought = category.Products.Where(p => !p.Bought).ToList();
                if (notBought.Count > 0)
                {
                    result.Add((category.Name, notBought));
                }
            }

            return result;
        }

        private void SaveData()
        {
            try
            {
                var json = JsonSerializer.Serialize(_lists, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    _lists = JsonSerializer.Deserialize<List<ShoppingList>>(json) ?? new List<ShoppingList>();
                }
            }
            catch { }
        }
    }
}
