using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso2___Pila
{
    internal class PilaArreglo
    {
        private int[] elementos; // El arreglo que guardará los datos
        private int tope;        // El índice del elemento de hasta arriba
        private int maximo;      // El tamaño máximo de la pila

        // Constructor: Al crear la pila, debes decirle de qué tamaño será
        public PilaArreglo(int tamaño)
        {
            maximo = tamaño;
            elementos = new int[maximo];
            tope = -1; // -1 significa que la pila está vacía
        }

        // Método INSERTAR (Push)
        public void Insertar(int valor)
        {
            // 1. Validar si la pila está llena
            if (tope == maximo - 1)
            {
                Console.WriteLine("¡Error! Stack Overflow. La pila está llena.");
                return;
            }

            // 2. Subimos el tope un nivel y guardamos el valor ahí
            tope++;
            elementos[tope] = valor;
            Console.WriteLine($"Se insertó: {valor} en el índice {tope}");
        }

        // Método ELIMINAR (Pop)
        public void Eliminar()
        {
            // 1. Validar si la pila está vacía
            if (tope == -1)
            {
                Console.WriteLine("¡Error! Stack Underflow. La pila está vacía.");
                return;
            }

            // 2. Extraemos el valor y bajamos el tope un nivel
            Console.WriteLine($"Se eliminó: {elementos[tope]}");
            tope--;
            // Nota: No borramos el dato del arreglo realmente, 
            // simplemente al bajar el 'tope', lo ignoramos. Se sobrescribirá después.
        }

        // Método BUSCAR
        public void Buscar(int valorABuscar)
        {
            bool encontrado = false;

            // Recorremos desde el tope hacia abajo (hasta el índice 0)
            for (int i = tope; i >= 0; i--)
            {
                if (elementos[i] == valorABuscar)
                {
                    // Para el usuario, la posición 1 es el tope. 
                    // Matemáticamente es: tope - i + 1
                    int posicionLogica = tope - i + 1;
                    Console.WriteLine($"Valor {valorABuscar} encontrado. (A {posicionLogica} posiciones del tope).");
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine($"El valor {valorABuscar} no está en la pila.");
            }
        }

        // Método LISTAR
        public void Listar()
        {
            if (tope == -1)
            {
                Console.WriteLine("La pila está vacía.");
                return;
            }

            Console.WriteLine("--- Pila (Del Tope al Fondo) ---");
            // Imprimimos desde el índice más alto ocupado hasta el 0
            for (int i = tope; i >= 0; i--)
            {
                Console.WriteLine($"[ {elementos[i]} ]");
            }
            Console.WriteLine("--------------------------------");
        }
    }
}
