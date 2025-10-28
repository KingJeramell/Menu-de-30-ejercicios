using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio3
    {
        public static void Ejecutar()
        {
            double monto, descuento;
            Console.WriteLine("ingrese monto");
            monto = double.Parse(Console.ReadLine());
            if (monto > 100)
            {
                descuento = monto * 0.1;
                Console.WriteLine("el monto {0} tiene un descuento del {1}", monto,
                descuento);
            }
            else if (monto <= 100 && monto > 0)
            {
                descuento = monto * 0.2;
                Console.WriteLine("el monto {0} tiene un descuento del {1}", monto,
                descuento);
            }
            else
            {
                Console.WriteLine("error el monto no puede ser negativo");
            }
            Console.ReadLine();
        }
    }
}