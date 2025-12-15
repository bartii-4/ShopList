using shoppingList.Controls;
using shoppingList.Models;
using shoppingList.Services;

namespace shoppingList.Views
{
    public partial class ShoppingListPage : ContentPage
    {
        private DataService _dataService;
        private ShoppingList _currentList;
        private int _currentListId;
        private bool _showingShoppingView = false;

        public ShoppingListPage()
        {
            InitializeComponent();
            _dataService = new DataService();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            
            if (_currentListId > 0)
            {
                _currentList = _dataService.GetList(_currentListId);
                LoadUI();
            }
        }

        public void SetListId(int listId)
        {
            _currentListId = listId;
            _currentList = _dataService.GetList(listId);
            Title = _currentList?.Name ?? "Shopping List";
            LoadUI();
        }

        private void LoadUI()
        {
            if (_currentList == null) return;

            CategoriesList.Children.Clear();
            RefreshCategoryPicker();

            if (_showingShoppingView)
            {
                LoadShoppingView();
            }
            else
            {
                LoadCategoryView();
            }
        }

        private void LoadCategoryView()
        {
            if (_currentList.Categories.Count == 0)
            {
                CategoriesList.Add(new Label
                {
                    Text = "No categories. Add one above!",
                    TextColor = Colors.Gray,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 30, 0, 0)
                });
                return;
            }

            foreach (var category in _currentList.Categories)
            {
                var categoryView = new CategoryView { BindingContext = category };
                var productsList = categoryView.FindByName<VerticalStackLayout>("ProductsList");

                if (productsList != null)
                {
                    var notBought = category.Products.Where(p => !p.Bought).ToList();
                    var bought = category.Products.Where(p => p.Bought).ToList();
                    var allProducts = notBought.Concat(bought).ToList();

                    foreach (var product in allProducts)
                    {
                        var productView = new ProductView
                        {
                            BindingContext = product,
                            ListId = _currentList.Id,
                            CategoryId = category.Id,
                            ProductId = product.Id
                        };
                        productsList.Children.Add(productView);
                    }
                }

                CategoriesList.Add(categoryView);
            }
        }

        private void LoadShoppingView()
        {
            var shoppingList = _dataService.GetShoppingList(_currentListId);

            if (shoppingList.Count == 0)
            {
                CategoriesList.Add(new Label
                {
                    Text = "All items bought!",
                    TextColor = Colors.Gray,
                    HorizontalTextAlignment = TextAlignment.Center,
                    FontSize = 16,
                    Margin = new Thickness(0, 30, 0, 0)
                });
                return;
            }

            foreach (var (categoryName, products) in shoppingList)
            {
                CategoriesList.Add(new Label
                {
                    Text = categoryName,
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 14,
                    TextColor = Color.FromArgb("#2196F3"),
                    Margin = new Thickness(0, 10, 0, 5)
                });

                var category = _currentList.Categories.FirstOrDefault(c => c.Name == categoryName);
                if (category != null)
                {
                    foreach (var product in products)
                    {
                        var productView = new ProductView
                        {
                            BindingContext = product,
                            ListId = _currentList.Id,
                            CategoryId = category.Id,
                            ProductId = product.Id
                        };
                        CategoriesList.Add(productView);
                    }
                }
            }
        }

        private void RefreshCategoryPicker()
        {
            CategoryPicker.Items.Clear();
            foreach (var category in _currentList.Categories)
            {
                CategoryPicker.Items.Add(category.Name);
            }
        }

        private void OnViewShoppingList(object sender, EventArgs e)
        {
            _showingShoppingView = !_showingShoppingView;
            LoadUI();
        }

        private async void OnAddCategory(object sender, EventArgs e)
        {
            var name = CategoryEntry.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                await DisplayAlert("Error", "Enter category name", "OK");
                return;
            }

            _dataService.AddCategory(_currentList.Id, name);
            CategoryEntry.Text = string.Empty;
            _currentList = _dataService.GetList(_currentList.Id);
            LoadUI();
        }

        private async void OnAddProduct(object sender, EventArgs e)
        {
            if (CategoryPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Error", "Select a category", "OK");
                return;
            }

            var name = ProductEntry.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                await DisplayAlert("Error", "Enter product name", "OK");
                return;
            }

            if (!int.TryParse(AmountEntry.Text, out int amount) || amount <= 0)
            {
                await DisplayAlert("Error", "Enter valid quantity", "OK");
                return;
            }

            var category = _currentList.Categories[CategoryPicker.SelectedIndex];
            _dataService.AddProduct(_currentList.Id, category.Id, name, amount);
            ProductEntry.Text = string.Empty;
            AmountEntry.Text = "1";
            _currentList = _dataService.GetList(_currentList.Id);
            LoadUI();
        }
    }
}
