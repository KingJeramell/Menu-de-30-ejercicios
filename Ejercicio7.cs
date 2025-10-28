using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio7
    {
        public static void Ejecutar()
        {
            double x, salario, horastrabajadas, tarifa, suma, numerotrabajadores;
            suma = 0;
            Console.Write("ingrese la cantidad de trabajadores: ");
            numerotrabajadores = double.Parse(Console.ReadLine());
            for (x = 1; x <= numerotrabajadores; x = x + 1)
            {
                Console.WriteLine(" trabajador {0}: ", x);
                Console.Write(" horas trabajasdas : ");
                horastrabajadas = double.Parse(Console.ReadLine());
                Console.Write(" tarifa : ");
                tarifa = double.Parse(Console.ReadLine());
                Console.WriteLine("");
                salario = horastrabajadas * tarifa;
                suma = suma + salario;
            }
            Console.WriteLine("la suma de los salarios es : {0}", suma);
            Console.ReadLine();
        }
    }
}