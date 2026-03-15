using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    internal class FindMax<T> (T a, T b, T c, T d, T e)
    {
        public T FindMaximum()
        {
            T max = a;

            if (Comparer<T>.Default.Compare(b, max) > 0)
                max = b;
            if (Comparer<T>.Default.Compare(c, max) > 0)
                max = c;
            if (Comparer<T>.Default.Compare(d, max) > 0)
                max = d;
            if (Comparer<T>.Default.Compare(e, max) > 0)
                max = e;

            return max;
        }

        public void Display() => Console.WriteLine($"Maximum value: {FindMaximum()}");
    }
}
