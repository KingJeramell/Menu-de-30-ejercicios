using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio23
    {
        public static void Ejecutar()
        {
            double catetoa, catetob, hipotenusa;
            Console.Write("Ingrese primer cateto: ");
            catetoa = double.Parse(Console.ReadLine());
            Console.Write("Ingrese segundo cateto: ");
            catetob = double.Parse(Console.ReadLine());
            hipotenusa = Math.Round(Math.Pow(Math.Pow(catetoa, 2) +
            Math.Pow(catetob, 2), 0.5), 2);
            Console.WriteLine("");
            Console.WriteLine("La hipotenusa es: {0}", hipotenusa);
            Console.ReadLine();
        }
    }
}
