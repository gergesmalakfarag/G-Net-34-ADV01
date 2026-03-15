using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{

    public class ProductRepository : IRepository<Product>
    {
        private List<Product> products = new List<Product>();

        public void Add(Product item)
        {
            products.Add(item);
        }

        public void Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.id == id);
            if (product != null)
            {
                products.Remove(product);
            }
        }

        public Product Get(int id)
        {
            return products.FirstOrDefault(p => p.id == id);
        }

        public void Update(Product item)
        {
            var product = products.FirstOrDefault(p => p.id == item.id);
            if (product != null)
            {
                product.Name = item.Name;
                product.Price = item.Price;
            }
        }
    }
}

