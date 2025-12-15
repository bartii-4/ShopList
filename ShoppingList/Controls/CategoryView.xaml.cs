namespace shoppingList.Controls
{
    public partial class CategoryView : ContentView
    {
        private bool _isOpen = false;

        public CategoryView()
        {
            InitializeComponent();
        }

        private void OnToggle(object sender, EventArgs e)
        {
            _isOpen = !_isOpen;
            ProductsList.IsVisible = _isOpen;
        }
    }
}
