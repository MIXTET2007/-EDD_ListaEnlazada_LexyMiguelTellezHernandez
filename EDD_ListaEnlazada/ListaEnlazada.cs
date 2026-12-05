using EDD_ListaEnlazada;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDD_ListaEnlazada
{
    internal class MiListaEnlazada
    {
        private Nodo? _inicio;
        private Nodo? _fin;
        private int _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        public bool EstaVacia
        {
            get { return _inicio == null; }
        }

        public int Cantidad
        {
            get { return _cantidad; }
        }

        // AGREGAR
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (_inicio == null)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin!.Siguiente = nuevo;
                _fin = nuevo;
            }

            _cantidad++;
        }

        // INSERTAR
        public void Insertar(int dato, int posicion)
        {
            if (posicion < 0 || posicion > _cantidad)
            {
                Console.WriteLine("Posición no válida.");
                return;
            }

            Nodo nuevo = new Nodo(dato);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;

                if (_fin == null)
                    _fin = nuevo;
            }
            else
            {
                Nodo actual = _inicio!;

                for (int i = 0; i < posicion - 1; i++)
                    actual = actual.Siguiente!;

                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;

                if (nuevo.Siguiente == null)
                    _fin = nuevo;
            }

            _cantidad++;
        }

        // ELIMINAR POR POSICIÓN
        public void Eliminar(int posicion)
        {
            if (posicion < 0 || posicion >= _cantidad)
            {
                Console.WriteLine("Posición no válida.");
                return;
            }

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;

                if (_inicio == null)
                    _fin = null;
            }
            else
            {
                Nodo actual = _inicio!;

                for (int i = 0; i < posicion - 1; i++)
                    actual = actual.Siguiente!;

                actual.Siguiente = actual.Siguiente!.Siguiente;

                if (actual.Siguiente == null)
                    _fin = actual;
            }

            _cantidad--;
            Console.WriteLine("Elemento eliminado correctamente.");
        }

        // ELIMINAR POR VALOR
        public void EliminarPorValor(int valor)
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            if (_inicio!.Dato == valor)
            {
                _inicio = _inicio.Siguiente;

                if (_inicio == null)
                    _fin = null;

                _cantidad--;
                Console.WriteLine("Elemento eliminado correctamente.");
                return;
            }

            Nodo actual = _inicio;

            while (actual.Siguiente != null &&
                   actual.Siguiente.Dato != valor)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente == null)
            {
                Console.WriteLine("El valor no se encuentra en la lista.");
                return;
            }

            actual.Siguiente = actual.Siguiente.Siguiente;

            if (actual.Siguiente == null)
                _fin = actual;

            _cantidad--;
            Console.WriteLine("Elemento eliminado correctamente.");
        }

        // CAMBIAR
        public void Cambiar(int posicion, int nuevoDato)
        {
            if (posicion < 0 || posicion >= _cantidad)
            {
                Console.WriteLine("Posición no válida.");
                return;
            }

            Nodo actual = _inicio!;

            for (int i = 0; i < posicion; i++)
                actual = actual.Siguiente!;

            actual.Dato = nuevoDato;
            Console.WriteLine("Elemento modificado correctamente.");
        }

        // COMPATIBILIDAD
        public void Modificar(int posicion, int nuevoDato)
        {
            Cambiar(posicion, nuevoDato);
        }

        // LLENAR ALEATORIAMENTE
        public void Llenar(int cantidad, int minimo, int maximo)
        {
            if (cantidad < 0 || minimo > maximo)
            {
                Console.WriteLine("Datos no válidos.");
                return;
            }

            _inicio = null;
            _fin = null;
            _cantidad = 0;

            Random aleatorio = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                int numero = (int)aleatorio.NextInt64(
                    (long)minimo, (long)maximo + 1);

                Agregar(numero);
            }
        }

        // CONVERTIR LISTA A TEXTO
        public override string ToString()
        {
            if (EstaVacia)
                return "La lista está vacía.";

            StringBuilder resultado = new StringBuilder();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                resultado.Append(actual.Dato);
                resultado.Append(" -> ");
                actual = actual.Siguiente;
            }

            resultado.Append("null");
            return resultado.ToString();
        }

        public void Mostrar()
        {
            Console.WriteLine(ToString());
        }

        // DETERMINAR SI ES PAR
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // DETERMINAR SI ES PRIMO
        public bool EsPrimo(int numero)
        {
            if (numero < 2)
                return false;

            for (int i = 2; i <= numero / i; i++)
            {
                if (numero % i == 0)
                    return false;
            }

            return true;
        }

        // OBTENER PARES
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    pares.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }

            return pares;
        }

        // OBTENER PRIMOS
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    primos.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }

            return primos;
        }

        // BÚSQUEDA SECUENCIAL
        public int BusquedaSecuencial(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // BÚSQUEDA SECUENCIAL MEJORADA
        public int BusquedaSecuencialMejorada(
            int valor, out int comparaciones)
        {
            Nodo? actual = _inicio;
            int posicion = 0;
            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;

                if (actual.Dato == valor)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // BUSCAR TODAS LAS APARICIONES Y DEVOLVER SUS POSICIONES
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);

                actual = actual.Siguiente;
                posicion++;
            }

            return posiciones;
        }

        // ORDENAMIENTO BURBUJA
        public void OrdenamientoBurbuja()
        {
            for (int i = 0; i < _cantidad - 1; i++)
            {
                Nodo? actual = _inicio;

                while (actual != null && actual.Siguiente != null)
                {
                    if (actual.Dato > actual.Siguiente.Dato)
                    {
                        int auxiliar = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = auxiliar;
                    }

                    actual = actual.Siguiente;
                }
            }
        }

        // ORDENAMIENTO POR SELECCIÓN
        public void OrdenamientoSeleccion()
        {
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo menor = actual;
                Nodo? siguiente = actual.Siguiente;

                while (siguiente != null)
                {
                    if (siguiente.Dato < menor.Dato)
                        menor = siguiente;

                    siguiente = siguiente.Siguiente;
                }

                int auxiliar = actual.Dato;
                actual.Dato = menor.Dato;
                menor.Dato = auxiliar;

                actual = actual.Siguiente;
            }
        }

        // ORDENAMIENTO POR INSERCIÓN
        public void OrdenamientoInsercion()
        {
            Nodo? ordenada = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo? siguiente = actual.Siguiente;

                if (ordenada == null || actual.Dato < ordenada.Dato)
                {
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    Nodo posicion = ordenada;

                    while (posicion.Siguiente != null &&
                           posicion.Siguiente.Dato <= actual.Dato)
                    {
                        posicion = posicion.Siguiente;
                    }

                    actual.Siguiente = posicion.Siguiente;
                    posicion.Siguiente = actual;
                }

                actual = siguiente;
            }

            _inicio = ordenada;
            _fin = _inicio;

            while (_fin != null && _fin.Siguiente != null)
                _fin = _fin.Siguiente;
        }
    }

}