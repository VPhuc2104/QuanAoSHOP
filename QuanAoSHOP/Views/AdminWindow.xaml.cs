using System.Windows;

namespace QuanAoSHOP
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
        }

        private void OpenProductsAdmin_Click(object sender, RoutedEventArgs e)
        {
            var pv = new ProductsAdminControl();
            AdminContent.Content = pv;
        }

        private void OpenOrders_Click(object sender, RoutedEventArgs e)
        {
            var ov = new OrdersAdminControl();
            AdminContent.Content = ov;
        }

        private void OpenReports_Click(object sender, RoutedEventArgs e)
        {
            var w = new ReportsWindow();
            w.Owner = this;
            w.ShowDialog();
        }
    }
}
