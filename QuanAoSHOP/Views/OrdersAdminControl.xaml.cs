using System.Windows.Controls;
using QuanAoSHOP.Services;

namespace QuanAoSHOP
{
    public partial class OrdersAdminControl : UserControl
    {
        private OrderService _os;
        public OrdersAdminControl()
        {
            InitializeComponent();
            var db = new Data.AppDbContext();
            _os = new OrderService(db);
            OrdersList.ItemsSource = _os.GetAll();
        }

        private void UpdateStatus_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is Models.Order o && StatusCombo.SelectedItem is ComboBoxItem cbi)
            {
                var newStatus = (cbi.Content ?? "").ToString();
                _os.UpdateStatus(o.Id, newStatus);
                OrdersList.ItemsSource = _os.GetAll();
            }
        }
    }
}
