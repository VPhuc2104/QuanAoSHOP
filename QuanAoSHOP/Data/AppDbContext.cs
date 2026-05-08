using System.Data.Entity;
using QuanAoSHOP.Models;

namespace QuanAoSHOP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=AppDb")
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
    }
}
