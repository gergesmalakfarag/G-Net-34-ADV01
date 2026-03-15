using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01.Q12
{
    public interface IDriveable
    {
        void Drive();
    }

    public interface IRefuelable
    {
        void Refuel(double liters);
    }
}
