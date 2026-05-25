using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso5___Cola
{
    internal class NodoJugador
    {
        public string Nombre { get; set; }
        public int Ping { get; set; }
        public NodoJugador Siguiente { get; set; } // Siguiente jugador detrás de este

        public NodoJugador(string nombre, int ping)
        {
            Nombre = nombre;
            Ping = ping;
            Siguiente = null;
        }
    }
}
