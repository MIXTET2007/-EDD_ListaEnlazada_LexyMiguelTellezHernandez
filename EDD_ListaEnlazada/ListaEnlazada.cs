using EDD_ListaEnlazada;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDD_ListaEnlazada
{
    internal class ListaEnlazada
    {
        private Nodo? primero;
        private int cantidad;

        public ListaEnlazada()
        {
            primero = null;
            cantidad = 0;
        }

        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo actual = primero;

                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }

                actual.Siguiente = nuevo;
            }

            cantidad++;
        }

        public void Insertar(int dato, int posicion)
        {
            if (posicion < 0 || posicion > cantidad)
            {
                Console.WriteLine("Posición no válida.");
                return;
            }

            Nodo nuevo = new Nodo(dato);

            if (posicion == 0)
            {
                nuevo.Siguiente = primero;
                primero = nuevo;
            }
            else
            {
                Nodo actual = primero!;

                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente!;
                }

                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }

            cantidad++;
        }

        public void Eliminar(int posicion)
        {
            if (posicion < 0 || posicion >= cantidad)
            {
                Console.WriteLine("Posición no válida.");
                return;
            }

            if (posicion == 0)
            {
                primero = primero!.Siguiente;
            }
            else
            {
                Nodo actual = primero!;

                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente!;
                }

                actual.Siguiente = actual.Siguiente!.Siguiente;
            }

            cantidad--;
        }

        public void Modificar(int posicion, int nuevoDato)
        {
            if (posicion < 0 || posicion >= cantidad)
            {
                Console.WriteLine("Posición no válida.");
                return;
            }

            Nodo actual = primero!;

            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }

            actual.Dato = nuevoDato;
        }

        public void Mostrar()
        {
            if (primero == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Nodo? actual = primero;

            while (actual != null)
            {
                Console.Write(actual.Dato + " -> ");
                actual = actual.Siguiente;
            }

            Console.WriteLine("null");
        }

        //commit 3


        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        public bool EsPrimo(int numero)
        {
            if (numero < 2)
            {
                return false;
            }

            for (int i = 2; i <= numero / i; i++)
            {
                if (numero % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        public void ObtenerPares()
        {
            Nodo? actual = primero;
            bool encontrado = false;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    Console.Write(actual.Dato + " ");
                    encontrado = true;
                }

                actual = actual.Siguiente;
            }

            if (!encontrado)
            {
                Console.Write("No hay números pares.");
            }

            Console.WriteLine();
        }

        public void ObtenerPrimos()
        {
            Nodo? actual = primero;
            bool encontrado = false;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    Console.Write(actual.Dato + " ");
                    encontrado = true;
                }

                actual = actual.Siguiente;
            }

            if (!encontrado)
            {
                Console.Write("No hay números primos.");
            }

            Console.WriteLine();
        }

        public int BusquedaSecuencial(int dato)
        {
            Nodo? actual = primero;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        public int BusquedaSecuencialMejorada(int dato)
        {
            if (primero == null)
            {
                return -1;
            }

            Nodo? actual = primero;
            int posicion = 0;

            while (actual != null && actual.Dato != dato)
            {
                actual = actual.Siguiente;
                posicion++;
            }

            if (actual != null)
            {
                return posicion;
            }

            return -1;
        }

        public void BuscarTodos(int dato)
        {
            Nodo? actual = primero;
            int posicion = 0;
            bool encontrado = false;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    Console.WriteLine("Dato encontrado en la posición: " + posicion);
                    encontrado = true;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            if (!encontrado)
            {
                Console.WriteLine("El dato no se encuentra en la lista.");
            }
        }
    }

}