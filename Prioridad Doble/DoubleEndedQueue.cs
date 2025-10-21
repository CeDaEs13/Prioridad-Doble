using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prioridad_Doble
{
    internal class DoubleEndedQueue
    {
        // Único puntero de la clase, como se solicitó.
        private Node head;

        public DoubleEndedQueue()
        {
            head = null;
        }

        public bool IsEmpty()
        {
            return head == null;
        }

        /// <summary>
        /// O(1) - Agrega un VIP al inicio de la fila.
        /// </summary>
        public void AddFront(string data)
        {
            Node newNode = new Node(data);

            if (IsEmpty())
            {
                head = newNode;
            }
            else
            {
                // El nuevo nodo apunta al antiguo 'head'
                newNode.Next = head;
                // El antiguo 'head' apunta 'Previous' al nuevo
                head.Previous = newNode;
                // 'head' ahora es el nuevo nodo
                head = newNode;
            }
            Console.WriteLine($"(+) {data} [VIP] se mete al frente.");
        }

        /// <summary>
        /// O(1) - Atiende a la persona del frente.
        /// </summary>
        public string RemoveFront()
        {
            if (IsEmpty())
            {
                Console.WriteLine("(!) La fila está vacía, no se puede atender a nadie.");
                return null;
            }

            // Guardamos el dato a devolver
            string data = head.Data;

            // Movemos 'head' al siguiente
            head = head.Next;

            // Si la fila no quedó vacía, rompemos el enlace 'Anterior'
            if (head != null)
            {
                head.Previous = null;
            }

            Console.WriteLine($"(-) {data} es atendido y entra.");
            return data;
        }

        /// <summary>
        /// O(n) - Una persona normal llega al final de la fila.
        /// (Debe recorrer la lista usando 'h' para encontrar el final).
        /// </summary>
        public void AddBack(string data)
        {
            Node newNode = new Node(data);

            if (IsEmpty())
            {
                head = newNode;
            }
            else
            {
                // Usamos 'h' (copia de head) para encontrar el último nodo, como se pidió.
                Node h = head;
                while (h.Next != null)
                {
                    h = h.Next;
                }

                // 'h' es ahora el último nodo
                h.Next = newNode;
                newNode.Previous = h;
            }
            Console.WriteLine($"(+) {data} se forma al final.");
        }

        /// <summary>
        /// O(n) - La última persona de la fila se va.
        /// (Debe recorrer la lista usando 'h' para encontrar el final).
        /// </summary>
        public string RemoveBack()
        {
            if (IsEmpty())
            {
                Console.WriteLine("(!) La fila está vacía, no se puede ir nadie.");
                return null;
            }

            // Usamos 'h' para encontrar el último nodo
            Node h = head;
            while (h.Next != null)
            {
                h = h.Next;
            }

            // 'h' es el último nodo
            string data = h.Data;

            if (h.Previous != null)
            {
                // Si no es el único nodo, cortamos el enlace
                h.Previous.Next = null;
            }
            else
            {
                // Si era el único nodo (h == head), vaciamos la lista
                head = null;
            }

            Console.WriteLine($"(-) {data} (el último) se aburre y se va.");
            return data;
        }

        /// <summary>
        /// Helper para mostrar el estado actual de la fila.
        /// </summary>
        public void PrintQueue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("\n[FILA VACÍA]");
                return;
            }

            // Usamos 'h' (copia de head) para imprimir
            Node h = head;
            Console.Write("\nFRENTE <-> ");
            while (h != null)
            {
                Console.Write($"[{h.Data}] <-> ");
                h = h.Next;
            }
            Console.WriteLine("FINAL");
        }
    }
}
