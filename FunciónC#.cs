using System;

namespace Funcio
{

    class Program
    {
        static string VerificarParidad(int numero)
        {
            if (numero % 2 == 0)
            {
                return "Par";

            }
            else
            {
                return "Impar";
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Por favor ingresa un número entero");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int nume))
            {
                string resultado = VerificarParidad(nume);
                Console.WriteLine($"El número {nume} es: {resultado}");

            }

        }
    }
}