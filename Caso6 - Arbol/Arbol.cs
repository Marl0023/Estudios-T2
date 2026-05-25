using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso6___Arbol
{
    internal class Arbol
    {
        private Nodo raiz; // El nodo principal del árbol

        public Arbol()
        {
            raiz = null; // Al principio el árbol está vacío
        }

        // Método público que llama el usuario desde el Main
        public void Insertar(int valor)
        {
            raiz = InsertarRecursivo(raiz, valor);
        }

        // Método privado auxiliar que hace la magia de la recursión
        private Nodo InsertarRecursivo(Nodo nodoActual, int valor)
        {
            // Caso Base: Si encontramos un espacio vacío, creamos el nodo ahí
            if (nodoActual == null)
            {
                nodoActual = new Nodo(valor);
                return nodoActual;
            }

            // Si el valor es MENOR, nos vamos por la izquierda
            if (valor < nodoActual.Valor)
            {
                nodoActual.Izquierdo = InsertarRecursivo(nodoActual.Izquierdo, valor);
            }
            // Si el valor es MAYOR, nos vamos por la derecha
            else if (valor > nodoActual.Valor)
            {
                nodoActual.Derecho = InsertarRecursivo(nodoActual.Derecho, valor);
            }

            return nodoActual; // Devolvemos el nodo sin cambios para mantener la estructura
        }
    }

}
