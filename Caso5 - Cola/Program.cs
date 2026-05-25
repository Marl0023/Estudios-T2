using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso5___Cola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ColaEspera s = new ColaEspera();
            s.EncolarJugador("Marlo",999);
            s.MostrarFila();
        }
    }
}
