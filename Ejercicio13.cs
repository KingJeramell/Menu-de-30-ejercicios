using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio13
    {
        public static void Ejecutar()
        {
            int numero, factorial, i;
            Console.Write("ingresar numero: ");
            numero = int.Parse(Console.ReadLine());
            factorial = 1;
            for (i = 1; i <= numero; i++)
                factorial = factorial * i; //factorial *= i
            Console.WriteLine("");
            Console.WriteLine("Factorial: ");
            Console.WriteLine(" {0}! = {1} ", numero, factorial);
            Console.ReadLine();
        }
    }
}
