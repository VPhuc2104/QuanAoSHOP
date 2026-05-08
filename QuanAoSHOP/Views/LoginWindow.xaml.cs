using System.Windows;
using QuanAoSHOP.Data;
using QuanAoSHOP.Services;

using System.Linq;

namespace QuanAoSHOP
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown(); // Thoát toàn bộ ứng dụng
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Password;
            using (var db = new AppDbContext())
            {
                var auth = new AuthService(db);
                var user = auth.Authenticate(username, password);
                if (user != null)
                {
                    MessageBox.Show($"Đăng nhập thành công. Xin chào {user.Username} ({user.Role})", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    // TODO: Open main window and pass user context
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Password;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using (var db = new AppDbContext())
            {
                var auth = new AuthService(db);
                var user = auth.Register(username, password);
                if (user != null)
                {
                    MessageBox.Show("Đăng ký thành công. Bạn có thể đăng nhập ngay.", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
