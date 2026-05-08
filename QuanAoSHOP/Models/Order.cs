using System;
using System.Collections.Generic;

namespace QuanAoSHOP.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public virtual List<OrderItem> Items { get; set; }
    }
}
