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

            Console.ReadKey();
        }
    }
}