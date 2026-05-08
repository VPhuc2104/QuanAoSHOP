using System.Windows;
using System.Windows.Controls;
using System.Linq;
using QuanAoSHOP.Models;
using QuanAoSHOP.Services;
using QuanAoSHOP.ViewModels;

namespace QuanAoSHOP
{
    public partial class ProductsWindow : Window
    {
        private readonly ProductsViewModel _vm;

        public ProductsWindow()
        {
            InitializeComponent();
            var db = new Data.AppDbContext();
            var ps = new ProductService(db);
            var cs = new CartService();
            _vm = new ProductsViewModel(ps, cs);
            ProductsList.ItemsSource = _vm.Products;
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            var p = (Models.Product)btn.Tag;
            // Use shared cart from App
            App.Cart.AddItem(p, 1);
            MessageBox.Show($"Đã thêm {p.Name} vào giỏ.", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenCart_Click(object sender, RoutedEventArgs e)
        {
            var w = new CartWindow();
            w.Owner = this;
            w.ShowDialog();
        }
        // Ensure method present for CartWindow reference
    }
}
