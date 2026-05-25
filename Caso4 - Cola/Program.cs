using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso4___Cola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cola c = new Cola();
            c.Insertar(1);
            c.Insertar(2);
            c.Insertar(3);
            c.Insertar(4);
            c.Insertar(5);
            c.Insertar(6);
            c.Listar();
            Console.WriteLine("\nPresiona ENTER para cerrar la pantalla...");
            Console.ReadLine();
        }

    }
}
