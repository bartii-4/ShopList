using shoppingList.Services;
using shoppingList.Models;

namespace shoppingList.Views
{
    public partial class ListsPage : ContentPage
    {
        private DataService _dataService;

        public ListsPage()
        {
            InitializeComponent();
            _dataService = new DataService();
            RefreshLists();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshLists();
        }

        void RefreshLists()
        {
            ListsContainer.Children.Clear();
            var lists = _dataService.GetAllLists();

            if (lists.Count == 0)
            {
                ListsContainer.Add(new Label 
                { 
                    Text = "No lists yet. Create one below!", 
                    TextColor = Colors.Gray,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0),
                    FontSize = 16
                });
                return;
            }

            foreach (var list in lists)
            {
                var frame = new Frame
                {
                    Padding = 15,
                    Margin = new Thickness(0, 5, 0, 5),
                    CornerRadius = 10,
                    HasShadow = true,
                    BorderColor = Color.FromArgb("#2196F3"),
                    BackgroundColor = Colors.White,
                    Content = CreateListItem(list)
                };
                ListsContainer.Add(frame);
            }
        }

        Grid CreateListItem(ShoppingList list)
        {
            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                ColumnSpacing = 10
            };

            var vStack = new VerticalStackLayout { Spacing = 3 };
            vStack.Add(new Label 
            { 
                Text = list.Name, 
                FontAttributes = FontAttributes.Bold, 
                FontSize = 18, 
                TextColor = Colors.Black 
            });

            var editBtn = new Button 
            { 
                Text = "Edit", 
                BackgroundColor = Color.FromArgb("#4CAF50"), 
                TextColor = Colors.White,
                Padding = new Thickness(10, 5),
                FontSize = 12
            };
            editBtn.Clicked += (s, e) => OnEditList(list);

            var deleteBtn = new Button 
            { 
                Text = "Delete", 
                BackgroundColor = Color.FromArgb("#f44336"), 
                TextColor = Colors.White,
                Padding = new Thickness(10, 5),
                FontSize = 12
            };
            deleteBtn.Clicked += async (s, e) => await OnDeleteList(list);

            grid.Add(vStack, 0, 0);
            grid.Add(editBtn, 1, 0);
            grid.Add(deleteBtn, 2, 0);

            return grid;
        }

        async void OnCreateList(object sender, EventArgs e)
        {
            var name = ListNameEntry.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                await DisplayAlert("Error", "Enter list name", "OK");
                return;
            }

            _dataService.CreateList(name);
            ListNameEntry.Text = string.Empty;
            RefreshLists();
        }

        async void OnEditList(ShoppingList list)
        {
            if (list != null)
            {
                var page = new ShoppingListPage();
                page.SetListId(list.Id);
                await Navigation.PushAsync(page);
            }
        }

        async Task OnDeleteList(ShoppingList list)
        {
            if (list != null)
            {
                var confirm = await DisplayAlert("Confirm", $"Delete '{list.Name}'?", "Yes", "No");
                if (confirm)
                {
                    _dataService.DeleteList(list.Id);
                    RefreshLists();
                }
            }
        }
    }
}
