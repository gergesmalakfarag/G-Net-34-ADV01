using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    public class Order : IDiscountable
    {
        public double TotalAmount { get; set; }

        public Order(double totalAmount)
        {
            TotalAmount = totalAmount;
        }

        public double ApplyDiscount(double percentage)
        {
            double discountAmount = TotalAmount * (percentage / 100);
            TotalAmount -= discountAmount;
            return TotalAmount;
        }
    
    }
}
