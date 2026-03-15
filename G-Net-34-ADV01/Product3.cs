using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    public class Product3 : Entity, IDiscountable
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product3() { } 

        public Product3(int id, string name, double price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public double ApplyDiscount(double percentage)
        {
            Price -= Price * (percentage / 100);
            return Price;
        }
    }
}
