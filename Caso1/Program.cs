using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PilaArreglo p = new PilaArreglo();
            if (p.Empty())
            {
                Console.WriteLine("Sin elementos");
            }
            p.Push(1);
            p.Push(2);
            p.Push(3);
            Console.WriteLine(p.Top().ToString());
            Console.WriteLine(p.ToString());
            if (p.Empty())
            {
                Console.WriteLine("Sin elementos");
            }
        }
    }
}
