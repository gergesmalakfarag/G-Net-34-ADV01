using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    internal class Repository<T> where T : class
    {
        private List<T> items;

        public Repository()
        {
            items = new List<T>();
        }

        public Repository(T repository)
        {
            items = new List<T>();
            items.Add(repository);
        }

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                throw new IndexOutOfRangeException("Index is out of range.");
            }
            return items[index];
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public List<T> GetAll()
        {
            return items;
        }
    }

}
