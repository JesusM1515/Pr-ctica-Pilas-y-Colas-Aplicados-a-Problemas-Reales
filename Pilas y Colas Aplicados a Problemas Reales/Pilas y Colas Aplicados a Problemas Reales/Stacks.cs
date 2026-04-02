namespace Pilas_y_Colas_Aplicados_a_Problemas_Reales
{
    internal class Stacks
    {
        private Stack<string> historial = new Stack<string>();

        // Visitar nueva pagina (push)
        public void Visitar(string pagina)
        {
            historial.Push(pagina);
            Console.WriteLine("Visitando: " + pagina);
        }

        // Regresar a la pagina anterior (pop)
        public void Regresar()
        {
            if (historial.Count > 1)
            {
                historial.Pop(); // elimina la actual
                Console.WriteLine("\nRegresando a: " + historial.Peek());
            }
            else
            {
                Console.WriteLine("No hay páginas anteriores");
            }
        }

        // Mostrar historial
        public void MostrarHistorial()
        {
            Console.WriteLine("\nHistorial:");
            foreach (var pagina in historial)
            {
                Console.WriteLine(pagina);
            }
        }
    }
}
