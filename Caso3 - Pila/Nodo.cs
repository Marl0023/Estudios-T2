using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso3___Pila
{
    internal class Nodo
    {
        public int Valor { get; set; }
        public Nodo Siguiente { get; set; } // Puntero al nodo de abajo

        public Nodo(int valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }
}
