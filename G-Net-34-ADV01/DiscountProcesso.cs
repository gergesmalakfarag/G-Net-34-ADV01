using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    public class DiscountProcesso<T> where T : IDiscountable
    {
        public void ProcessDiscount(T item, double percentage)
        {
            double newTotal = item.ApplyDiscount(percentage);
            Console.WriteLine($"New total after {percentage}% discount: {newTotal}");
        }
    }
}
