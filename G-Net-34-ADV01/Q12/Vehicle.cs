using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01.Q12
{
    public class Vehicle
    {
        public string Model { get; set; }

        public void ShowModel()
        {
            Console.WriteLine($"Vehicle Model: {Model}");
        }
    }
}
