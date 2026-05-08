using System.Linq;
using System.Text;
using System.Windows;

namespace QuanAoSHOP
{
    public partial class ReportsWindow : Window
    {
        public ReportsWindow()
        {
            InitializeComponent();
        }

        private void RevenueAll_Click(object sender, RoutedEventArgs e)
        {
            var db = new Data.AppDbContext();
            var orders = db.Orders.ToList();
            var total = orders.Sum(o => o.Total);
            var sb = new StringBuilder();
            sb.AppendLine($"Tổng doanh thu từ {orders.Count} đơn: {total:N0} VND");
            ReportText.Text = sb.ToString();
        }

        private void StockReport_Click(object sender, RoutedEventArgs e)
        {
            var db = new Data.AppDbContext();
            var products = db.Products.ToList();
            var sb = new StringBuilder();
            sb.AppendLine("Báo cáo tồn kho:");
            foreach (var p in products)
            {
                sb.AppendLine($"- {p.Name}: {p.Stock}");
            }
            ReportText.Text = sb.ToString();
        }
    }
}
