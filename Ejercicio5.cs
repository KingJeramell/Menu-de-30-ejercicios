using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio5
    {
        public static void Ejecutar()
        {
            int tiempo, dias, horas, minutos, x;
            Console.WriteLine("ingrese un tiempo en minutos");
            tiempo = int.Parse(Console.ReadLine());
            if (tiempo >= 0)
            {
                dias = (tiempo - (tiempo % 60)) / 1440;
                x = tiempo % 1440;
                horas = (x - (x % 60)) / 60;
                minutos = x % 60;
                Console.WriteLine("equivale a {0} dias con {1} horas y {2} minutos", dias,
                horas, minutos);
            }
            else
            {
                Console.WriteLine("el tiempo no puede ser negativo");
            }
            Console.ReadLine();
        }
    }
}