namespace EDD_ListaEnlazada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();

            Console.WriteLine("AGREGAR ELEMENTOS");
            lista.Agregar(10);
            lista.Agregar(20);
            lista.Agregar(40);
            lista.Mostrar();

            Console.WriteLine("\nINSERTAR ELEMENTO");
            lista.Insertar(30, 2);
            lista.Mostrar();

            Console.WriteLine("\nMODIFICAR ELEMENTO");
            lista.Modificar(1, 99);
            lista.Mostrar();

            Console.WriteLine("\nELIMINAR ELEMENTO");
            lista.Eliminar(2);
            lista.Mostrar();

            Console.WriteLine("\nANÁLISIS NUMÉRICO");

            Console.WriteLine("Números pares:");
            lista.ObtenerPares();

            Console.WriteLine("Números primos:");
            lista.ObtenerPrimos();

            Console.WriteLine("\nCOMPROBAR SI UN NÚMERO ES PAR");
            Console.WriteLine("El 20 es par: " + lista.EsPar(20));

            Console.WriteLine("\nCOMPROBAR SI UN NÚMERO ES PRIMO");
            Console.WriteLine("El 7 es primo: " + lista.EsPrimo(7));

            Console.WriteLine("\nBÚSQUEDA SECUENCIAL");
            int posicion = lista.BusquedaSecuencial(99);

            if (posicion != -1)
            {
                Console.WriteLine("Elemento encontrado en la posición: " + posicion);
            }
            else
            {
                Console.WriteLine("Elemento no encontrado.");
            }

            Console.WriteLine("\nBÚSQUEDA SECUENCIAL MEJORADA");
            int posicionMejorada = lista.BusquedaSecuencialMejorada(40);

            if (posicionMejorada != -1)
            {
                Console.WriteLine("Elemento encontrado en la posición: " + posicionMejorada);
            }
            else
            {
                Console.WriteLine("Elemento no encontrado.");
            }

            Console.WriteLine("\nBUSCAR TODOS");
            lista.BuscarTodos(10);

            Console.ReadKey();
        }
    }
}