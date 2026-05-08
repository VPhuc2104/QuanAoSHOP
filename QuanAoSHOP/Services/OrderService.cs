using System;
using System.Linq;
using QuanAoSHOP.Data;
using QuanAoSHOP.Models;

namespace QuanAoSHOP.Services
{
    public class OrderService
    {
        private readonly AppDbContext _db;

        public OrderService(AppDbContext db)
        {
            _db = db;
        }

        public Order Create(Order order)
        {
            order.CreatedAt = DateTime.UtcNow;
            _db.Orders.Add(order);
            _db.SaveChanges();
            return order;
        }

        public Order GetById(int id)
        {
            return _db.Orders.Find(id);
        }

        public System.Collections.Generic.IEnumerable<Order> GetAll()
        {
            // Include items
            return _db.Orders.Include("Items").ToList();
        }

        public void UpdateStatus(int id, string status)
        {
            var o = _db.Orders.Find(id);
            if (o == null) return;
            o.Status = status;
            _db.SaveChanges();
        }
    }
}
