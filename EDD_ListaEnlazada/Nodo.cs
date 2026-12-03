using System;
using System.Collections.Generic;
using System.Text;

namespace EDD_ListaEnlazada
{
    internal class Nodo
    {
        public int Dato { get; set; }

        public Nodo? Siguiente { get; set; }

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}