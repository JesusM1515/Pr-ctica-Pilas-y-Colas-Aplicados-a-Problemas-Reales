namespace Pilas_y_Colas_Aplicados_a_Problemas_Reales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("[Ejercicio 1: Navegación en un navegador web]");
            Stacks nav = new Stacks();

            nav.Visitar("google.com");
            nav.Visitar("youtube.com");
            nav.Visitar("github.com");

            nav.MostrarHistorial();

            nav.Regresar();
            nav.MostrarHistorial();

            Console.WriteLine("\n[Ejercicio 2:  Atención de clientes en un banco]");
            Queues banco = new Queues();

            banco.LlegarCliente("Juan");
            banco.LlegarCliente("María");
            banco.LlegarCliente("Carlos");

            banco.MostrarCola();

            banco.ClienteActual();

            banco.AtenderCliente();

            banco.MostrarCola();
        }
    }
}
