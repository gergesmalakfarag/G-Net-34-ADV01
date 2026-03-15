using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    internal class Pair<Tkey, TValue>
    {
        public Tkey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(Tkey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public void Display() => Console.WriteLine($"Key: {Key}, Value: {Value}");

    }
}
