using System.Collections.Generic;
using System.Linq;
using QuanAoSHOP.Models;

namespace QuanAoSHOP.Services
{
    public class CartService
    {
        private readonly List<OrderItem> _items = new List<OrderItem>();

        public IEnumerable<OrderItem> GetItems() => _items.ToList();

        public void AddItem(Product p, int quantity = 1)
        {
            var ex = _items.FirstOrDefault(i => i.ProductId == p.Id);
            if (ex != null)
            {
                ex.Quantity += quantity;
            }
            else
            {
                _items.Add(new OrderItem
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    UnitPrice = p.Price,
                    Quantity = quantity
                });
            }
        }

        public void RemoveItem(int productId)
        {
            var ex = _items.FirstOrDefault(i => i.ProductId == productId);
            if (ex != null) _items.Remove(ex);
        }

        public void Clear() => _items.Clear();

        public decimal Total() => _items.Sum(i => i.UnitPrice * i.Quantity);
    }
}
