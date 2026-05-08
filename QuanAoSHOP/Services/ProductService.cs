using System.Collections.Generic;
using System.Linq;
using QuanAoSHOP.Data;
using QuanAoSHOP.Models;

namespace QuanAoSHOP.Services
{
    public class ProductService
    {
        private readonly AppDbContext _db;

        public ProductService(AppDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Product> GetAll()
        {
            return _db.Products.ToList();
        }

        public Product GetById(int id)
        {
            return _db.Products.Find(id);
        }

        public Product Create(Product p)
        {
            _db.Products.Add(p);
            _db.SaveChanges();
            return p;
        }

        public void Update(Product p)
        {
            var ex = _db.Products.Find(p.Id);
            if (ex == null) return;
            ex.Name = p.Name;
            ex.Description = p.Description;
            ex.Price = p.Price;
            ex.Stock = p.Stock;
            ex.Category = p.Category;
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var ex = _db.Products.Find(id);
            if (ex == null) return;
            _db.Products.Remove(ex);
            _db.SaveChanges();
        }
    }
}
