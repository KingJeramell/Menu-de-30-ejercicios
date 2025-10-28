using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio9
    {
        public static void Ejecutar()
        {
            double promedio, ca, cd, x, nota, acumuladasdesapro, acumuladasapro, acumuladas,
promedioaprobadas, promediodesaprobadas;
            string resp;
            x = 1;
            ca = 0;
            cd = 0;
            acumuladas = 0;
            acumuladasapro = 0;
            acumuladasdesapro = 0;
            do
            {
                Console.Write(" Introduce la nota: ");
                nota = int.Parse(Console.ReadLine());
                Console.Write(" ¿deseas ingresar otra nota?: ");
                resp = Console.ReadLine();
                Console.WriteLine("");
                if (nota <= 10.5 && nota >= 0)
                {
                    cd = cd + 1;
                    acumuladasdesapro = acumuladasdesapro + nota;
                }
                else if (nota > 10.5 && nota < 20)
                {
                    ca = ca + 1;
                    acumuladasapro = acumuladasapro + nota;
                }
                acumuladas = acumuladas + nota;
                x = cd + ca;
                promedioaprobadas = Math.Round(acumuladasapro / ca, 1);
                promediodesaprobadas = Math.Round(acumuladasdesapro / cd, 1);
                promedio = Math.Round(acumuladas / x, 1);
            }
            while (resp == "si");
            Console.Clear();
            Console.WriteLine("la cantidad de notas desaprobadas es: " + cd);
            Console.WriteLine("la cantidad de notas aprobadas es: " + ca);
            Console.WriteLine("el promedio de las notas aprobadas es: " +
            promedioaprobadas);
            Console.WriteLine("el promedio de las notas desaprobadas es: " +
            promediodesaprobadas);
            Console.WriteLine("el promedio final es: " + promedio);
            Console.ReadLine();
        }
    }
}