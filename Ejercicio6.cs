using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio6
    {
        public static void Ejecutar()
        {
            int x, numero, suma;
            Console.Write("ingrese el numero N : ");
            numero = int.Parse(Console.ReadLine());
            suma = 0;
            for (x = 1; x <= numero; x = x + 1)
            {
                suma = suma + x;
                Console.WriteLine("n{0}: {1}", x, x);
            }
            Console.WriteLine("");
            Console.WriteLine("La suma de la serie es: {0}", suma);
            Console.ReadLine();
        }
    }
}