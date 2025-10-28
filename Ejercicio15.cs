using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio15
    {
        public static void Ejecutar()
        {
            int suma, producto, x;
            suma = 0;
            producto = 1;
            for (x = 20; x <= 30; x = x + 2)
            {
                suma = suma + x;
                producto = producto * x;
            }
            Console.WriteLine("Rango : numeros pares del 20 al 30");
            Console.WriteLine("");
            Console.WriteLine("La suma es: " + suma);
            Console.WriteLine("El producto es: " + producto);
            Console.ReadLine();
        }
    }
      
}

