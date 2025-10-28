using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio22
    {
        public static void Ejecutar()
        {
            double ladoa, ladob, ladoc, sm, areatriangulo;
            Console.Write("ingrese lado A: ");
            ladoa = double.Parse(Console.ReadLine());
            Console.Write("ingrese lado B: ");
            ladob = double.Parse(Console.ReadLine());
            Console.Write("ingrese lado C: ");
            ladoc = double.Parse(Console.ReadLine());
            sm = (ladoa + ladob + ladoc) / 2;
            areatriangulo = Math.Round(Math.Pow(sm * (sm - ladoa) * sm * (sm - ladob) * sm
            * (sm - ladoc), 0.5), 2);
            Console.WriteLine("El area del triangulo es: " + areatriangulo);
            Console.ReadLine();
        }
    }
}
