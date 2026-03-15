using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01.Q12
{
    internal class Garage<T> where T : Vehicle, IDriveable, IRefuelable, new()
    {
        private List<T> vehicles = new List<T>();

        public void AddVehicle(T vehicle) => vehicles.Add(vehicle);

        public T CreateVehicle() => new T();

        public void TestDriveAll()
        {
            foreach (var v in vehicles)
            {
                v.ShowModel();
                v.Drive();
            }
        }

        public void RefuelAll(double liters)
        {
            foreach (var v in vehicles)
            {
                v.Refuel(liters);
            }
        }
    }
}
