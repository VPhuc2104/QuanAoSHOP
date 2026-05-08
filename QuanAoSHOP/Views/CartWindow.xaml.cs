using System.Linq;
using System.Windows;
using QuanAoSHOP.Models;

namespace QuanAoSHOP
{
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh()
        {
            CartList.ItemsSource = null;
            CartList.ItemsSource = App.Cart.GetItems().ToList();
            TotalText.Text = $"Tổng: {App.Cart.Total():N0} VND";
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (CartList.SelectedItem is OrderItem item)
            {
                App.Cart.RemoveItem(item.ProductId);
                Refresh();
            }
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            var db = new Data.AppDbContext();
            var orderService = new Services.OrderService(db);
            var order = new Order
            {
                CustomerName = "Khách lẻ",
                CustomerAddress = "",
                Status = "Đang xử lý",
                Total = App.Cart.Total(),
                Items = App.Cart.GetItems().ToList()
            };
            orderService.Create(order);
            MessageBox.Show($"Tạo đơn thành công (#{order.Id})", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
            App.Cart.Clear();
            Refresh();
        }
    }
}
