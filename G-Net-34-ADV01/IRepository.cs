using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    public interface IRepository<T>
    {
        T Get(int id);
        void Add(T item);
        void Update(T item);
        void Delete(int id);

    }
}
