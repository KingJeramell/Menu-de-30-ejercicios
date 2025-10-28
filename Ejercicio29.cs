using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio29
    {
        public static void Ejecutar()
        {
            string deporte;
            int vole, fut, aje, basq, c;
            vole = 0;
            fut = 0;
            aje = 0;
            basq = 0;
            c = 1;
            Console.WriteLine("LOS DEPORTES A INGRESAR PUEDEN SER FUTBOL,BASQUET, VOLEY Y AJEDREZ");
do
            {
                c = c + 1;
                Console.Write("Ingrese deporte del {0}º alumno : ", c -
                1);
                deporte = (Console.ReadLine());
                if (deporte == "voley")
                {
                    vole = vole + 1;
                }
                else if (deporte == "futbol")
                {
                    fut = fut + 1;
                }
                else if (deporte == "basquet")
                {
                    basq = basq + 1;
                }
                else if (deporte == "ajedrez")
                {
                    aje = aje + 1;
                }
                else
                {
                    Console.WriteLine("error deporte no valido");
                }
            }
            while (c <= 10);
            Console.WriteLine("");
            Console.WriteLine("cantidad de voley: " + vole);
            Console.WriteLine("cantidad de futbol: " + fut);
            Console.WriteLine("cantidad de basquet: " + basq);
            Console.WriteLine("cantidad de ajedrez: " + aje);
            Console.ReadLine();
        }
    }
}
