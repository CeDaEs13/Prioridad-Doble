using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prioridad_Doble
{
    internal class Node
    {
        // El dato (nombre de la persona)
        public string Data { get; set; }

        // Enlace a la siguiente persona en la fila
        public Node Next { get; set; }

        // Enlace a la persona anterior en la fila
        public Node Previous { get; set; }

        public Node(string data)
        {
            this.Data = data;
            this.Next = null;
            this.Previous = null;
        }
    }
}
