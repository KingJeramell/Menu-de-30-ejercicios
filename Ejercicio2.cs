using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio2
    {
        public static void Ejecutar()
        {
            double sueldo, sueldoneto, descuento;
            Console.WriteLine("ingrese el sueldo");
            sueldo = double.Parse(Console.ReadLine());
            if (sueldo <= 1000 && sueldo >= 0)
            {
                descuento = sueldo * 0.1;
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}",
                descuento, sueldoneto);
            }
            else if (sueldo <= 2000 && sueldo >= 0)
            {
                descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}",
                descuento, sueldoneto);
            }
            else if (sueldo > 2000)
            {
                descuento = (sueldo - 2000) * 0.03 + (1000 * 0.05) + (1000 * 0.10);
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}",
                descuento, sueldoneto);
            }
            else
                Console.WriteLine("error el sueldo no puede ser negativo");
            Console.ReadLine();
        }
    }
}