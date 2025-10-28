using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio14
    {
        public static void Ejecutar()
        {
            double suma, media, x, numero;
            suma = 0;
            for (x = 1; x <= 100; x = x + 1)
            {
                Console.Write("ingrese {0}º numero: ", x);
                numero = double.Parse(Console.ReadLine());
                suma = suma + numero;
            }
            media = Math.Round(suma / 100, 2);
            Console.WriteLine("");
            Console.WriteLine("la media de los 100 numero ingresados es: " + media);
            Console.ReadLine();
        }
    }
}
