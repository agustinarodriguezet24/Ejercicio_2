using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Perro 1
            Perro perro1 = new Perro();

            perro1.Nombre = "Negro";
            perro1.Raza = "Labrador";
            perro1.Altura = "60cm";

            Console.WriteLine("---- Perro 1 ----");

            perro1.Dormir();

            Console.WriteLine(perro1.Comer("Hamburguesa"));


            // Perro 2
            Perro perro2 = new Perro("Luna", "Poodle", "30cm");

            Console.WriteLine("\n---- Perro 2 ----");

            perro2.Ladrar();

            Console.WriteLine(perro2.Comer("Pollo"));

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}

