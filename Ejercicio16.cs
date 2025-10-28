using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio16
    {
        public static void Ejecutar()
        {
            string caracter;
            int x;
            x = 1;
            do
            {
                Console.WriteLine("ingrese caracter");
                caracter = Console.ReadLine();
                if (caracter.Equals("a") || (caracter.Equals("e")) ||
                (caracter.Equals("i")) || (caracter.Equals("o")) || (caracter.Equals("u")))
                    x = 0;
            }
            while (x == 1);
            Console.WriteLine("");
            Console.WriteLine("La primera vocal ingresada fue: " + caracter);
            Console.ReadLine();
        }
    }
}
