using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso6___Arbol
{
    internal class Nodo
    {
        public int Valor { get; set; }
        public Nodo Izquierdo { get; set; } // Puntero a los menores
        public Nodo Derecho { get; set; }   // Puntero a los mayores

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }
}
