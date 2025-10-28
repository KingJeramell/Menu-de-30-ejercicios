using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio18
    {
        public static void Ejecutar()
        {
            Console.Title = "soluciones de la ecuacion cuadratica";
            double coefA, coefB, coefC, disc, s1, s2, s3, raiz1, raiz2, raizima1,
            raizima2;
            Console.WriteLine("dada la ecuacion aX2 + bx + c = 0 ingresar los coeficientes a, b, c para calcular las posibles valores de X");
            Console.WriteLine();
            Console.WriteLine("ingrese el coeficiente a");
            coefA = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el coeficiente b");
            coefB = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el coeficiente c");
            coefC = double.Parse(Console.ReadLine());
            disc = (Math.Pow(coefB, 2) - 4 * coefA * coefC);
            if (coefA == 0)
                Console.WriteLine("esta no es una ecuacion cuadratica coeficiente 'a' debe ser diferente de 0");
            else
            if (disc > 0)
            {
                s1 = Math.Round((-coefB + Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                s2 = Math.Round((-coefB - Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                Console.WriteLine(" el discriminante es positivo y se han obtenido las siguientes soluciones: x1 = {0} y x2 = {1}", s1, s2);

            }
            else if (disc == 0)
            {
                s3 = Math.Round((-coefB / (2 * coefA)), 2);
                Console.WriteLine(" el discriminante es 0 se obtiene la siguiente solucion: s = {0} ", s3);
            }
            else if ((4 * coefA * coefC) > (Math.Pow(coefB, 2)))
            {
                raiz1 = Math.Round(-coefB / (2 * coefA), 3);
                raizima1 = Math.Round(Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB,
                2)) / (2 * coefA), 4);
                raiz2 = Math.Round(-coefB / (2 * coefA), 3);
                raizima2 = Math.Round(-Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB,
                2)) / (2 * coefA), 4);
                Console.WriteLine(" discrimiante es {0} se obtienen las siguientes raices imaginarias: x1 = {1} +i({2}) , x2 = {3} +i({4})", disc, raiz1, raizima1, raiz2,raizima2);
            }
            Console.ReadLine();
        }
    }
}
