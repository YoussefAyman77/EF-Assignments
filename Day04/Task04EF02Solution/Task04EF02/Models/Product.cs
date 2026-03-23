using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task04EF02.Models
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // FK
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }
    }
}
