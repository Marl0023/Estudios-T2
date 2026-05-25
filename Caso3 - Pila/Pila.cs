using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso3___Pila
{
    internal class Pila
    {
        private Nodo tope; // Siempre apunta al elemento de más arriba

        public Pila()
        {
            tope = null; // Al nacer, la pila está vacía
        }

        // Método INSERTAR (Push)
        public void Insertar(int valor)
        {
            Nodo nuevoNodo = new Nodo(valor);
            nuevoNodo.Siguiente = tope; // El nuevo nodo se engancha al que antes era el tope
            tope = nuevoNodo;           // Ahora el nuevo nodo es el rey (el nuevo tope)
            Console.WriteLine($"Se insertó: {valor}");
        }

        // Método ELIMINAR (Pop)
        public void Eliminar()
        {
            if (tope == null)
            {
                Console.WriteLine("La pila está vacía. No hay nada que eliminar.");
                return;
            }

            Console.WriteLine($"Se eliminó: {tope.Valor}");
            tope = tope.Siguiente; // El tope ahora pasa a ser el nodo que estaba abajo
        }

        // Método BUSCAR
        public void Buscar(int valorABuscar)
        {
            Nodo actual = tope;
            int posicion = 1; // Empezamos a contar desde el tope hacia abajo
            bool encontrado = false;

            while (actual != null)
            {
                if (actual.Valor == valorABuscar)
                {
                    Console.WriteLine($"Valor {valorABuscar} encontrado en la posición {posicion} (desde el tope).");
                    encontrado = true;
                    break; // Lo encontramos, dejamos de buscar
                }
                actual = actual.Siguiente; // Bajamos un nivel
                posicion++;
            }

            if (!encontrado)
            {
                Console.WriteLine($"El valor {valorABuscar} no está en la pila.");
            }
        }

        // Método LISTAR
        public void Listar()
        {
            if (tope == null)
            {
                Console.WriteLine("La pila está vacía.");
                return;
            }

            Console.WriteLine("--- Contenido de la Pila (Del Tope al Fondo) ---");
            Nodo actual = tope;
            while (actual != null)
            {
                Console.WriteLine($"[ {actual.Valor} ]");
                actual = actual.Siguiente;
            }
            Console.WriteLine("------------------------------------------------");
        }
    }
}
