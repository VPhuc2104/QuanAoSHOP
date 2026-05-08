using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanAoSHOP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenProducts_Click(object sender, RoutedEventArgs e)
        {
            var w = new ProductsWindow();
            w.Owner = this;
            w.ShowDialog();
        }

        private void OpenLogin_Click(object sender, RoutedEventArgs e)
        {
            var w = new LoginWindow();
            w.Owner = this;
            w.ShowDialog();
        }
    }
}
