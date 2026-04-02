namespace Pilas_y_Colas_Aplicados_a_Problemas_Reales
{
    internal class Queues
    {
        private Queue<string> cola = new Queue<string>();

        // Llega cliente (enqueue)
        public void LlegarCliente(string nombre)
        {
            cola.Enqueue(nombre);
            Console.WriteLine(nombre + " ha llegado al banco");
        }

        // Atender cliente (dequeue)
        public void AtenderCliente()
        {
            if (cola.Count > 0)
            {
                string cliente = cola.Dequeue();
                Console.WriteLine("\nAtendiendo a: " + cliente);
            }
            else
            {
                Console.WriteLine("No hay clientes en espera");
            }
        }

        // Mostrar clientes en espera
        public void MostrarCola()
        {
            Console.WriteLine("\nClientes en espera:");
            foreach (var cliente in cola)
            {
                Console.WriteLine(cliente);
            }
        }

        // Mostrar cliente actual
        public void ClienteActual()
        {
            if (cola.Count > 0)
            {
                Console.WriteLine("\nCliente actual: " + cola.Peek());
            }
            else
            {
                Console.WriteLine("No hay clientes siendo atendidos");
            }
        }
    }
}
