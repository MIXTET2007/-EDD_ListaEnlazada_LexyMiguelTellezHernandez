using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EDD_ListaEnlazada
{
    internal class PruebasRendimiento
    {
        public static void Ejecutar()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("       PRUEBAS DE RENDIMIENTO");
            Console.WriteLine("======================================");

            MiListaEnlazada lista = new MiListaEnlazada();

            // PRUEBA CON MÁS DE 500,000 REGISTROS
            Console.WriteLine("\nGENERANDO 500001 REGISTROS...");

            MedirTiempo("Agregar 500001 registros", () =>
            {
                for (int i = 0; i < 500001; i++)
                {
                    lista.Agregar(i % 1000);
                }
            });

            Console.WriteLine("Registros almacenados: " + lista.Cantidad);

            // BÚSQUEDA SECUENCIAL
            MedirTiempo("Búsqueda secuencial", () =>
            {
                lista.BusquedaSecuencial(999);
            });

            // BÚSQUEDA MEJORADA
            int comparaciones = 0;

            MedirTiempo("Búsqueda mejorada", () =>
            {
                lista.BusquedaSecuencialMejorada(999, out comparaciones);
            });

            Console.WriteLine("Comparaciones realizadas: " + comparaciones);

            // BUSCAR TODOS
            MiListaEnlazada posiciones = new MiListaEnlazada();

            MedirTiempo("Buscar todas las apariciones", () =>
            {
                posiciones = lista.BuscarTodos(999);
            });

            Console.WriteLine("Apariciones encontradas: " + posiciones.Cantidad);

            // OBTENER PARES
            MiListaEnlazada pares = new MiListaEnlazada();

            MedirTiempo("Obtener números pares", () =>
            {
                pares = lista.ObtenerPares();
            });

            Console.WriteLine("Números pares encontrados: " + pares.Cantidad);

            // OBTENER PRIMOS
            MiListaEnlazada primos = new MiListaEnlazada();

            MedirTiempo("Obtener números primos", () =>
            {
                primos = lista.ObtenerPrimos();
            });

            Console.WriteLine("Números primos encontrados: " + primos.Cantidad);

            // PRUEBAS DE ORDENAMIENTO CON 2000 REGISTROS
            Console.WriteLine("\nPRUEBAS DE ORDENAMIENTO");
            Console.WriteLine("Se utilizarán 2000 registros para evitar");
            Console.WriteLine("tiempos excesivos en algoritmos cuadráticos.");

            MiListaEnlazada burbuja = CrearListaOrdenamiento();
            MiListaEnlazada seleccion = CrearListaOrdenamiento();
            MiListaEnlazada insercion = CrearListaOrdenamiento();

            MedirTiempo("Ordenamiento burbuja (2000 registros)", () =>
            {
                burbuja.OrdenamientoBurbuja();
            });

            MedirTiempo("Ordenamiento selección (2000 registros)", () =>
            {
                seleccion.OrdenamientoSeleccion();
            });

            MedirTiempo("Ordenamiento inserción (2000 registros)", () =>
            {
                insercion.OrdenamientoInsercion();
            });

            Console.WriteLine("\n======================================");
            Console.WriteLine("       PRUEBAS FINALIZADAS");
            Console.WriteLine("======================================");
            Console.WriteLine("Total de registros principales: " + lista.Cantidad);
        }

        // CREAR LISTA PARA LOS ORDENAMIENTOS
        private static MiListaEnlazada CrearListaOrdenamiento()
        {
            MiListaEnlazada lista = new MiListaEnlazada();

            for (int i = 2000; i > 0; i--)
            {
                lista.Agregar(i);
            }

            return lista;
        }

        // MEDIR Y MOSTRAR TIEMPOS
        private static void MedirTiempo(string nombre, Action proceso)
        {
            Stopwatch cronometro = Stopwatch.StartNew();

            proceso();

            cronometro.Stop();

            double nanosegundos =
                cronometro.ElapsedTicks * 1000000000.0 /
                Stopwatch.Frequency;

            Console.WriteLine("\n" + nombre);
            Console.WriteLine("Minutos: " +
                cronometro.Elapsed.TotalMinutes.ToString("F6"));
            Console.WriteLine("Segundos: " +
                cronometro.Elapsed.TotalSeconds.ToString("F6"));
            Console.WriteLine("Milisegundos: " +
                cronometro.Elapsed.TotalMilliseconds.ToString("F3"));
            Console.WriteLine("Nanosegundos: " +
                nanosegundos.ToString("F0"));
        }
    }
}
