using System.Windows;
using System.Windows.Controls;
using QuanAoSHOP.Data;
using QuanAoSHOP.Services;

namespace QuanAoSHOP
{
    public partial class ProductsAdminControl : UserControl
    {
        private ProductService _ps;
        public ProductsAdminControl()
        {
            InitializeComponent();
            var db = new AppDbContext();
            _ps = new ProductService(db);
            AdminProductsList.ItemsSource = _ps.GetAll();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var p = new Models.Product { Name = "Sản phẩm mới", Price = 100000m, Stock = 10 };
            _ps.Create(p);
            AdminProductsList.ItemsSource = _ps.GetAll();
        }
    }
}
