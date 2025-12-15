using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace shoppingList.Models
{
    public class Product : INotifyPropertyChanged
    {
        private string _name;
        private int _amount;
        private bool _bought;
        private bool _optional;

        public int Id { get; set; }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public int Amount
        {
            get => _amount;
            set { _amount = value; OnPropertyChanged(); }
        }

        public bool Bought
        {
            get => _bought;
            set { _bought = value; OnPropertyChanged(); }
        }

        public bool Optional
        {
            get => _optional;
            set { _optional = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
