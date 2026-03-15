using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    internal class Swap<T> (T a, T b)
    {
        public void SwapValues()
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public void Display() => Console.WriteLine($"After Swap: a = {a}, b = {b}");

    }
}
