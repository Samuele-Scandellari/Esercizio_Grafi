using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esGrafi
{
    public class Nodo<T>
    {
        public T Valore { get; set; }
        public List<Nodo<T>> Prossimi { get; set; } = new List<Nodo<T>>();
    }
}
