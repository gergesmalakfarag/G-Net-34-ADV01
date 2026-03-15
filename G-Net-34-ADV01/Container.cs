using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    internal class Container<T>
    {
        private T[] _items;
        private int _count;
        public Container(int capacity)
        {
            _items = new T[capacity];
            _count = 0;
        }
        public void Add(T item)
        {
            if (_count < _items.Length)
            {
                _items[_count] = item;
                _count++;
            }
            else
            {
                throw new InvalidOperationException("Container is full.");
            }
        }
        public T Get(int index)
        {
            if (index >= 0 && index < _count)
            {
                return _items[index];
            }
            else
            {
                throw new IndexOutOfRangeException("Index is out of range.");
            }
   
     }

    }
}