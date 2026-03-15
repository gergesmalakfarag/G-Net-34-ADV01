using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01.Q12
{
    public class Car : Vehicle, IDriveable, IRefuelable
    {
        public double Fuel { get; set; }

        public Car() { Fuel = 50; }

        public void Drive()
        {
            Fuel -= 10;
            Console.WriteLine($"{Model} is driving. Fuel left: {Fuel}");
        }

        public void Refuel(double liters)
        {
            Fuel += liters;
            Console.WriteLine($"{Model} refueled {liters} liters. Total fuel: {Fuel}");
        }
    }
}
