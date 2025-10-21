using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prioridad_Doble
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Ejemplo de Cola Doble (Deque) - Fila del Concierto ---");

            // Se crea la fila (la cola doble)
            DoubleEndedQueue filaConcierto = new DoubleEndedQueue();

            // La gente empieza a llegar
            filaConcierto.AddBack("Braulio");
            filaConcierto.AddBack("Oscar");
            filaConcierto.AddBack("Pariz");
            filaConcierto.PrintQueue();
            // FRENTE <-> [Braulio] <-> [Oscar] <-> [Pariz] <-> FINAL

            Console.WriteLine("\n-------------------------------------");

            // Llega un VIP
            filaConcierto.AddFront("VIP Abdiel");
            filaConcierto.PrintQueue();
            // FRENTE <-> [VIP Abdiel] <-> [Braulio] <-> [Oscar] <-> [Pariz] <-> FINAL

            Console.WriteLine("\n-------------------------------------");

            // Se atiende al primero (el VIP)
            filaConcierto.RemoveFront();
            filaConcierto.PrintQueue();
            // FRENTE <-> [Braulio] <-> [Oscar] <-> [Pariz] <-> FINAL

            Console.WriteLine("\n-------------------------------------");

            // La última persona (Pariz) se aburre y se va
            filaConcierto.RemoveBack();
            filaConcierto.PrintQueue();
            // FRENTE <-> [Braulio] <-> [Oscar] <-> FINAL

            Console.WriteLine("\n-------------------------------------");

            // Se atiende a la siguiente persona (Braulio)
            filaConcierto.RemoveFront();
            filaConcierto.PrintQueue();
            // FRENTE <-> [Oscar] <-> FINAL

            Console.ReadKey();
        }
    }
}
