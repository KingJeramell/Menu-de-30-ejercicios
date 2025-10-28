using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio27
    {
        public static void Ejecutar()
        {
            double caja, egreso, cont, totalegresos, restocaja;
            totalegresos = 0;
            caja = 371;
            cont = 0;
            do
            {
                cont = cont + 1;
                Console.Write("Ingrese {0} egreso: ", cont);
                egreso = double.Parse(Console.ReadLine());
                totalegresos = totalegresos + egreso;
                restocaja = caja - totalegresos;
            }
            while (egreso != -1);
            {
                Console.WriteLine("");
                Console.WriteLine("El total de egresos es: {0}",
                totalegresos + 1);
                Console.WriteLine("Lo sobrante en caja es: {0}",
                restocaja - 1);
                Console.ReadLine();
            }
        }
    }
}
