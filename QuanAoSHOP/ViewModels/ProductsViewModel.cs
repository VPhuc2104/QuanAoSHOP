using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using QuanAoSHOP.Models;
using QuanAoSHOP.Services;

namespace QuanAoSHOP.ViewModels
{
    public class ProductsViewModel : INotifyPropertyChanged
    {
        private readonly ProductService _productService;
        private readonly CartService _cartService;

        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();

        public ProductsViewModel(ProductService productService, CartService cartService)
        {
            _productService = productService;
            _cartService = cartService;
            Load();
        }

        public void Load()
        {
            Products.Clear();
            foreach (var p in _productService.GetAll()) Products.Add(p);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
