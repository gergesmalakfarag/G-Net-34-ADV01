using System;
using System.Collections.Generic;

namespace G_Net_34_ADV01
{
    public class Repository2<T> where T : Entity, IDiscountable, new()
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T CreateNew()
        {
            return new T(); 
        }

        public void ApplyDiscountToAll(double percentage)
        {
            foreach (var item in items)
            {
                item.ApplyDiscount(percentage); 
            }
        }

        public void ShowAll()
        {
            foreach (var item in items)
            {
                item.ShowId(); 

                var product = item as Product3;
                if (product != null)
                {
                    Console.WriteLine($"Name: {product.Name}, Price: {product.Price}");
                }
                else
                {
                    Console.WriteLine("Unknown item type");
                }
            }
        }
    }
}


