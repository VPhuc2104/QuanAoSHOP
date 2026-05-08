using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using QuanAoSHOP.Data;
using QuanAoSHOP.Services;

using System.Data.Entity;

namespace QuanAoSHOP
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // Shared cart instance for the application
        public static Services.CartService Cart { get; } = new Services.CartService();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Ensure database is created and seed admin user
            Database.SetInitializer(new CreateDatabaseIfNotExists<AppDbContext>());
            using (var db = new AppDbContext())
            {
                db.Database.Initialize(false);
                var auth = new AuthService(db);
                if (!db.Users.Any())
                {
                    auth.Register("admin", "admin123", "Admin");
                }
                // Seed sample products
                if (!db.Products.Any())
                {
                    db.Products.Add(new Models.Product { Name = "Áo thun Basic", Description = "Áo thun cotton, form ôm", Price = 150000m, Stock = 50, Category = "Áo" });
                    db.Products.Add(new Models.Product { Name = "Quần jean xanh", Description = "Quần jean co giãn", Price = 350000m, Stock = 30, Category = "Quần" });
                    db.Products.Add(new Models.Product { Name = "Váy dự tiệc", Description = "Váy nữ sang trọng", Price = 650000m, Stock = 10, Category = "Váy" });
                    db.Products.Add(new Models.Product { Name = "Áo khoác dù", Description = "Áo khoác chống nước", Price = 420000m, Stock = 20, Category = "Áo" });
                    db.SaveChanges();
                }
            }
        }
    }
}
