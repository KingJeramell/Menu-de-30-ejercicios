using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio4
    {
        public static void Ejecutar()
        {
            int tiemposegundos, minutos, segundosrestantes;
            Console.WriteLine("ingrese el tiempo en segundos");
            tiemposegundos = int.Parse(Console.ReadLine());
            if (tiemposegundos < 60 && tiemposegundos > 0)
            {
                segundosrestantes = 60 - tiemposegundos;
                Console.WriteLine("Le falta {0} segundos para convertirse en minuto",
                segundosrestantes);
            }
            else if (tiemposegundos >= 60)
            {
                minutos = (tiemposegundos - (tiemposegundos % 60)) / 60;
                segundosrestantes = tiemposegundos % 60;
                Console.WriteLine("equivale a {0} minutos y le faltan {1} segundos para convertirse en minuto", minutos, segundosrestantes);
            }
            else
            {
                Console.WriteLine("la cantidad de segundos debe ser un numero positivo");
            }
            Console.ReadLine();
        }
    }
}