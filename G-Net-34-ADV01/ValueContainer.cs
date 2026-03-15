using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    internal class ValueContainer<T> where T : struct
    {
        private List<T> values;

        public ValueContainer()
        {
            values = new List<T>();
        }

        public void Add(T value)
        {
            values.Add(value);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= values.Count)
            {
                Console.WriteLine("Index is out of range.");
            }
            return values[index];
        }
    }
}
