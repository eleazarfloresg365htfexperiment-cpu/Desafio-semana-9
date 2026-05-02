using System;
using System.Text.RegularExpressions;

namespace ExtraerCorreos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string texto = "Este es mi correo electrónico: eleazarfloresg365htfexperiment@gmail.com. Por favor, envíeme un correo con sus comentarios.";

            string patron = @"[a-zA-Z0-9._-]+@[a-zA-Z.]+\.com";

            MatchCollection correos = Regex.Matches(texto, patron);

            if (correos.Count > 0)
            {
                Console.WriteLine("Correos encontrados:\n");

                foreach (Match correo in correos)
                {
                    Console.WriteLine($"Tu correo es: {correo.Value}");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron correos en el texto.");
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
