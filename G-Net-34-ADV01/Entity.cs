using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV01
{
    public class Entity
    {
        public int Id { get; set; }

        public void ShowId()
        {
            Console.WriteLine($"Id: {Id}");
        }
    }
}
