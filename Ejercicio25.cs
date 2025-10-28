using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio25
    {
        public static void Ejecutar()
        {
            double consumo, descuento, total, c;
            c = 1;
            total = 0;
            do
            {
                c = c + 1;
                Console.Write("Ingrese {0}º consumo: ", c - 1);
                consumo = double.Parse(Console.ReadLine());
                if (consumo > 130)
                {
                    descuento = consumo * 0.15;
                }
                else
                {
                    descuento = 0;
                }
                consumo = consumo - descuento;
                total = total + consumo;
            }
            while (c <= 130);
            Console.WriteLine("");
            Console.WriteLine("El total de los consumos es: " + total);
            Console.WriteLine("FIN DEL PROCESO");
            Console.ReadLine();
        }

    }
}
