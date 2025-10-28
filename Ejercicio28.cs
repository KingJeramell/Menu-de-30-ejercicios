using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio28
    {
        public static void Ejecutar()
        {
            double nota1, nota2, promedio;
            Console.Write("ingrese primera nota: ");
            nota1 = double.Parse(Console.ReadLine());
            Console.Write("ingrese seunda nota: ");
            nota2 = double.Parse(Console.ReadLine());
            promedio = (nota1 + nota2) / 2;
            if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
            {
                if (promedio >= 10.5 && promedio <= 20)
                {
                    Console.WriteLine("");
                    Console.WriteLine("Promedio: " + promedio);
                    Console.WriteLine("aprobado");
                }
                else
                {
                    Console.WriteLine("");
                    Console.WriteLine("Promedio: " + promedio);
                    Console.WriteLine("desaprobado");
                }
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("EROR... Las notas ingresadas no se encuentran en la escala vigesimal(0 - 20)");
            }
            Console.ReadLine();
        }
    }
}
