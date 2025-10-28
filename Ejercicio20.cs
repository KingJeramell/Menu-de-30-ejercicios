using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio20
    {
        public static void Ejecutar()
        {
            double numero, c, cubo, raizcuadrada; ;
            c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO Nº{0}:", c);
                Console.Write("ingrese un numero: ");
                numero = double.Parse(Console.ReadLine());
                if (numero != 0)
                {
                    cubo = Math.Pow(numero, 3);
                    raizcuadrada = Math.Round(Math.Pow(numero, 0.5), 2);
                    Console.WriteLine("El cubo es: " + cubo);
                    Console.WriteLine("La raiz cuadrada es: " + raizcuadrada);
                    Console.WriteLine("");
                }
            }
            while (numero != 0);
            Console.WriteLine("");
            Console.WriteLine("FINAL DEL PROCESO");
            Console.ReadLine();
        }
    }
}
