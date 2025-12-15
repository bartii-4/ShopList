using shoppingList.Models;
using shoppingList.Services;

namespace shoppingList.Controls
{
    public partial class ProductView : ContentView
    {
        private DataService _dataService;
        public int ListId { get; set; }
        public int CategoryId { get; set; }
        public int ProductId { get; set; }

        public ProductView()
        {
            InitializeComponent();
            _dataService = new DataService();
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            
            if (BindingContext is Product product)
            {
                UpdateVisuals(product);
            }
        }

        private void OnBoughtChanged(object sender, CheckedChangedEventArgs e)
        {
            _dataService.UpdateProductBought(ListId, CategoryId, ProductId);
            
            if (BindingContext is Product product)
            {
                UpdateVisuals(product);
            }
        }

        private void OnOptionalChanged(object sender, CheckedChangedEventArgs e)
        {
            _dataService.UpdateProductOptional(ListId, CategoryId, ProductId);
            
            if (BindingContext is Product product)
            {
                UpdateVisuals(product);
            }
        }

        private void UpdateVisuals(Product product)
        {
            if (product.Bought)
            {
                NameLabel.TextDecorations = TextDecorations.Strikethrough;
                NameLabel.TextColor = Colors.Gray;
                AmountLabel.TextColor = Colors.Gray;
            }
            else if (product.Optional)
            {
                NameLabel.TextDecorations = TextDecorations.None;
                NameLabel.TextColor = Colors.Orange;
                AmountLabel.TextColor = Colors.Orange;
            }
            else
            {
                NameLabel.TextDecorations = TextDecorations.None;
                NameLabel.TextColor = Colors.Black;
                AmountLabel.TextColor = Colors.Black;
            }
        }
    }
}
