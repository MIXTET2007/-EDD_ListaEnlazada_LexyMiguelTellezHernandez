using System;
using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("¿Deseas ejecutar las pruebas de rendimiento? (S/N): ");
            string respuesta = Console.ReadLine() ?? "";

            if (respuesta.ToUpper() == "S")
            {
                PruebasRendimiento.Ejecutar();
            }

            MiListaEnlazada lista = new MiListaEnlazada();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("       LISTA ENLAZADA SIMPLE");
                Console.WriteLine("================================");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Insertar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Cambiar");
                Console.WriteLine("5. Mostrar Lista");
                Console.WriteLine("6. Llenar Aleatoriamente");
                Console.WriteLine("7. Obtener Pares");
                Console.WriteLine("8. Obtener Primos");
                Console.WriteLine("9. Búsqueda Secuencial");
                Console.WriteLine("10. Búsqueda Mejorada");
                Console.WriteLine("11. Buscar Todos");
                Console.WriteLine("12. Ordenamiento Burbuja");
                Console.WriteLine("13. Ordenamiento Selección");
                Console.WriteLine("14. Ordenamiento Inserción");
                Console.WriteLine("15. Salir");
                Console.WriteLine("================================");

                Console.Write("Selecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingresa una opción válida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa el número que deseas agregar: ");
                        int datoAgregar = LeerEntero();

                        MedirTiempo(() => lista.Agregar(datoAgregar));
                        Console.WriteLine("Elemento agregado correctamente.");
                        break;

                    case 2:
                        Console.Write("Ingresa el número que deseas insertar: ");
                        int datoInsertar = LeerEntero();

                        Console.Write("Ingresa la posición: ");
                        int posicionInsertar = LeerEntero();

                        MedirTiempo(() => lista.Insertar(
                            datoInsertar, posicionInsertar));
                        break;

                    case 3:
                        Console.WriteLine("1. Eliminar por posición");
                        Console.WriteLine("2. Eliminar por valor");
                        Console.Write("Selecciona una opción: ");

                        int tipoEliminar = LeerEntero();

                        if (tipoEliminar == 1)
                        {
                            Console.Write("Ingresa la posición: ");
                            int posicionEliminar = LeerEntero();

                            MedirTiempo(() => lista.Eliminar(posicionEliminar));
                        }
                        else if (tipoEliminar == 2)
                        {
                            Console.Write("Ingresa el valor: ");
                            int valorEliminar = LeerEntero();

                            MedirTiempo(() => lista.EliminarPorValor(valorEliminar));
                        }
                        else
                        {
                            Console.WriteLine("Opción no válida.");
                        }
                        break;

                    case 4:
                        Console.Write("Ingresa la posición que deseas cambiar: ");
                        int posicionCambiar = LeerEntero();

                        Console.Write("Ingresa el nuevo número: ");
                        int nuevoDato = LeerEntero();

                        MedirTiempo(() => lista.Cambiar(
                            posicionCambiar, nuevoDato));
                        break;

                    case 5:
                        Console.WriteLine("Contenido de la lista:");

                        MedirTiempo(() =>
                        {
                            Console.WriteLine(lista.ToString());
                        });

                        Console.WriteLine("Cantidad de elementos: " + lista.Cantidad);
                        Console.WriteLine("¿Está vacía?: " + lista.EstaVacia);
                        break;

                    case 6:
                        Console.Write("¿Cuántos elementos deseas generar?: ");
                        int cantidad = LeerEntero();

                        Console.Write("Ingresa el valor mínimo: ");
                        int minimo = LeerEntero();

                        Console.Write("Ingresa el valor máximo: ");
                        int maximo = LeerEntero();

                        MedirTiempo(() => lista.Llenar(
                            cantidad, minimo, maximo));

                        Console.WriteLine("Lista generada.");
                        Console.WriteLine("Cantidad: " + lista.Cantidad);
                        break;

                    case 7:
                        MiListaEnlazada pares = new MiListaEnlazada();

                        MedirTiempo(() => pares = lista.ObtenerPares());

                        Console.WriteLine("Números pares:");
                        Console.WriteLine(pares.ToString());
                        break;

                    case 8:
                        MiListaEnlazada primos = new MiListaEnlazada();

                        MedirTiempo(() => primos = lista.ObtenerPrimos());

                        Console.WriteLine("Números primos:");
                        Console.WriteLine(primos.ToString());
                        break;

                    case 9:
                        Console.Write("Ingresa el número que deseas buscar: ");
                        int buscar = LeerEntero();
                        int posicion = -1;

                        MedirTiempo(() =>
                            posicion = lista.BusquedaSecuencial(buscar));

                        if (posicion != -1)
                            Console.WriteLine("Elemento encontrado en la posición: " + posicion);
                        else
                            Console.WriteLine("Elemento no encontrado.");
                        break;

                    case 10:
                        Console.Write("Ingresa el número que deseas buscar: ");
                        int buscarMejorado = LeerEntero();

                        int comparaciones = 0;
                        int posicionMejorada = -1;

                        MedirTiempo(() =>
                            posicionMejorada = lista.BusquedaSecuencialMejorada(
                                buscarMejorado, out comparaciones));

                        if (posicionMejorada != -1)
                            Console.WriteLine("Elemento encontrado en la posición: " + posicionMejorada);
                        else
                            Console.WriteLine("Elemento no encontrado.");

                        Console.WriteLine("Número de comparaciones: " + comparaciones);
                        break;

                    case 11:
                        Console.Write("Ingresa el número que deseas buscar: ");
                        int buscarTodos = LeerEntero();

                        MiListaEnlazada posiciones = new MiListaEnlazada();

                        MedirTiempo(() =>
                            posiciones = lista.BuscarTodos(buscarTodos));

                        Console.WriteLine("Posiciones encontradas:");
                        Console.WriteLine(posiciones.ToString());
                        break;

                    case 12:
                        Console.WriteLine("Ordenando mediante burbuja...");
                        MedirTiempo(() => lista.OrdenamientoBurbuja());
                        Console.WriteLine("Lista ordenada.");
                        break;

                    case 13:
                        Console.WriteLine("Ordenando mediante selección...");
                        MedirTiempo(() => lista.OrdenamientoSeleccion());
                        Console.WriteLine("Lista ordenada.");
                        break;

                    case 14:
                        Console.WriteLine("Ordenando mediante inserción...");
                        MedirTiempo(() => lista.OrdenamientoInsercion());
                        Console.WriteLine("Lista ordenada.");
                        break;

                    case 15:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 15);
        }

        // LEER NÚMEROS ENTEROS
        static int LeerEntero()
        {
            int numero;

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Ingresa un número entero válido: ");
            }

            return numero;
        }

        // MEDIR TIEMPO DE EJECUCIÓN
        static void MedirTiempo(Action proceso)
        {
            Stopwatch cronometro = Stopwatch.StartNew();

            proceso();

            cronometro.Stop();

            MostrarTiempo(cronometro);
        }

        // MOSTRAR LAS UNIDADES DE TIEMPO
        static void MostrarTiempo(Stopwatch cronometro)
        {
            double nanosegundos =
                cronometro.ElapsedTicks * 1000000000.0 /
                Stopwatch.Frequency;

            Console.WriteLine("\n----- TIEMPO DE EJECUCIÓN -----");
            Console.WriteLine("Minutos: " +
                cronometro.Elapsed.TotalMinutes.ToString("F6"));
            Console.WriteLine("Segundos: " +
                cronometro.Elapsed.TotalSeconds.ToString("F6"));
            Console.WriteLine("Milisegundos: " +
                cronometro.Elapsed.TotalMilliseconds.ToString("F3"));
            Console.WriteLine("Nanosegundos: " +
                nanosegundos.ToString("F0"));
            Console.WriteLine("-------------------------------");
        }
    }
}