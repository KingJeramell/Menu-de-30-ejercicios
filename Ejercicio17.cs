using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio17
    {
        public static void Ejecutar()
        {
            double numero, pf;
            Console.WriteLine("ingrese un numero");
            numero = double.Parse(Console.ReadLine());
            pf = Math.Truncate(numero);
            if (numero == pf)
                Console.WriteLine("no tiene parte fraccionaria");
            else
                Console.WriteLine("tiene parte fraccionaria");
            Console.ReadLine();
        }
    }
}
