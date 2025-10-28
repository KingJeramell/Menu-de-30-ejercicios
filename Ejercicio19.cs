using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio19
    {
        public static void Ejecutar()
        {
            double num1, num2, c, suma, resta, multiplicacion, division;  c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO Nº{0}:", c);
                Console.Write("ingrese primer numero: ");
                num1 = double.Parse(Console.ReadLine());
                Console.Write("ingrese segundo numero: ");
                num2 = double.Parse(Console.ReadLine());
                suma = num1 + num2;
                resta = num1 - num2;
                multiplicacion = num1 * num2;
                division = Math.Round(num1 / num2, 2);
                Console.WriteLine("");
                Console.WriteLine("La suma es: " + suma);
                Console.WriteLine("La resta es : " + resta);
                Console.WriteLine("La multiplicacion es: " + multiplicacion);
                Console.WriteLine("La division es: " + division);
                Console.WriteLine(" ");
            }
            while (c <= 9);
            Console.WriteLine("final del proceso");
            Console.ReadLine();
        }
    }
}
