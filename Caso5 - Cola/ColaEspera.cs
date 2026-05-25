using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso5___Cola
{
    internal class ColaEspera
    {
        private NodoJugador frente;
        private NodoJugador final;

        public ColaEspera()
        {
            frente = null;
            final = null;
        }

        // INSERTAR: Llega un jugador a la fila
        public void EncolarJugador(string nombre, int ping)
        {
            NodoJugador nuevoJugador = new NodoJugador(nombre, ping);

            if (frente == null)
            {
                frente = nuevoJugador;
                final = nuevoJugador;
            }
            else
            {
                final.Siguiente = nuevoJugador;
                final = nuevoJugador;
            }
            Console.WriteLine($"[+] {nombre} (Ping: {ping}ms) se ha unido a la fila de espera.");
        }

        // ELIMINAR: El jugador del frente entra a la partida
        public void DesencolarJugador()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay jugadores en espera.");
                return;
            }

            Console.WriteLine($"[!] {frente.Nombre} ha sido conectado al servidor de juego. (Saliendo de la fila)");
            frente = frente.Siguiente;

            if (frente == null)
            {
                final = null;
            }
        }

        // LISTAR: Ver quiénes están esperando
        public void MostrarFila()
        {
            if (frente == null)
            {
                Console.WriteLine("La fila de espera está vacía.");
                return;
            }

            Console.WriteLine("\n=== JUGADORES EN FILA DE ESPERA ===");
            NodoJugador actual = frente;
            int posicion = 1;

            while (actual != null)
            {
                Console.WriteLine($"{posicion}. {actual.Nombre} | Ping: {actual.Ping}ms");
                actual = actual.Siguiente;
                posicion++;
            }
            Console.WriteLine("===================================\n");
        }
    }
}
