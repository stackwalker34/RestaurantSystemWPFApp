using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RestoranApp.Wpf.ViewModels.Base
{
    public class BaseListViewModel<T> : ObservableObject where T : class
    {
        private ObservableCollection<T> _items = new();

        public ObservableCollection<T> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }

        private T? _selectedItem;

        public T? SelectedItem
        {
            get => _selectedItem;
            set => SetProperty(ref _selectedItem, value);
        }

        public ICommand? RefreshCommand { get; set; }

        public ICommand? InsertCommand { get; set; }

        public ICommand? UpdateCommand { get; set; }

        public ICommand? DeleteCommand { get; set; }
    }
}
