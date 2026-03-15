using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    internal class GenericFactory<T> where T : new()
    {
        public T CreateInstance()
        {
            return new T();
        }


    }
    public class Product2
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        public Product2()
        {
            Id = 1;
            Name = "Product";
            Price = 9.99;
        }
    }

}
