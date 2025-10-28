using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio26
    {
        public static void Ejecutar()
        {
            int numero, suma, x;
            suma = 0;
            Console.Write("Ingrese el numero enesimo: ");
            numero = int.Parse(Console.ReadLine());
            if (numero < 8)
            {
                Console.WriteLine("");
                Console.WriteLine("Error el numero ingresado es menor a 8");
            }
            else
            {
                for (x = 8; x <= numero; x = x + 1)
                {
                    suma = suma + x;
                }
                Console.WriteLine("");
                Console.WriteLine("La suma de la serie de rango 8 hasta {0}, con un incremento de 1 es: {1}", numero, suma);
            }
            Console.ReadLine();
        }
    }
}