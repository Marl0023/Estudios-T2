using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso4___Cola
{
    internal class Cola
    {
        private Nodo frente; // Apunta al primer elemento (el que va a salir)
        private Nodo final;  // Apunta al último elemento (el que acaba de entrar)

        public Cola()
        {
            frente = null;
            final = null;
        }

        // Método INSERTAR (Enqueue) - Siempre entra por el FINAL
        public void Insertar(int valor)
        {
            Nodo nuevoNodo = new Nodo(valor);

            if (frente == null)
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                final.Siguiente = nuevoNodo;
                final = nuevoNodo;
            }
            Console.WriteLine($"Se encoló: {valor}");
        }

        // Método ELIMINAR (Dequeue) - Siempre sale por el FRENTE
        public void Eliminar()
        {
            if (frente == null)
            {
                Console.WriteLine("La cola está vacía. No hay nada que eliminar.");
                return;
            }

            Console.WriteLine($"Se desencoló: {frente.Valor}");

            // El frente se recorre al siguiente en la fila
            frente = frente.Siguiente;

            // Si al eliminar, el frente quedó nulo (la cola se vació), 
            // debemos asegurarnos de que el 'final' también sea nulo.
            if (frente == null)
            {
                final = null;
            }
        }

        // Método BUSCAR
        public void Buscar(int valorABuscar)
        {
            Nodo actual = frente;
            int turno = 1;
            bool encontrado = false;

            while (actual != null)
            {
                if (actual.Valor == valorABuscar)
                {
                    Console.WriteLine($"Valor {valorABuscar} encontrado. Es el turno #{turno} en la fila.");
                    encontrado = true;
                    break;
                }
                actual = actual.Siguiente;
                turno++;
            }

            if (!encontrado)
            {
                Console.WriteLine($"El valor {valorABuscar} no está en la cola.");
            }
        }

        // Método LISTAR
        public void Listar()
        {
            if (frente == null)
            {
                Console.WriteLine("La cola está vacía.");
                return;
            }

            Console.WriteLine("--- Cola (Del Frente al Final) ---");
            Nodo actual = frente;
            while (actual != null)
            {
                Console.Write($"[ {actual.Valor} ] -> ");
                actual = actual.Siguiente;
            }
            Console.WriteLine("FIN");
            Console.WriteLine("----------------------------------");
        }
    }
}
