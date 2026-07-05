using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    internal class Perro
    {
        // Atributos privados
        private string nombre;
        private string raza;
        private string altura;

        // Propiedades públicas
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Raza
        {
            get { return raza; }
            set { raza = value; }
        }

        public string Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        // Constructor vacío
        public Perro()
        {

        }

        // Constructor con parámetros
        public Perro(string nombre, string raza, string altura)
        {
            this.nombre = nombre;
            this.raza = raza;
            this.altura = altura;
        }

        // Metodo Dormir
        public void Dormir()
        {
            Console.WriteLine($"{nombre} está durmiendo...");
        }

        // Metodo Ladrar
        public void Ladrar()
        {
            Console.WriteLine($"{nombre} dice: ¡Guau! ¡Guau!");
        }

        // Metodo Comer
        public string Comer(string carne)
        {
            return $"{nombre} mide {altura} y comerá: {carne}";
        }
    }
}
