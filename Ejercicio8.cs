using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio8
    {
        public static void Ejecutar()
        {
            double horastrabajadas, tarifa, salario;
            Console.Write("ingrese horas trabajadas: ");
            horastrabajadas = double.Parse(Console.ReadLine());
            Console.Write("ingrese tarifa: ");
            tarifa = double.Parse(Console.ReadLine());
            salario = horastrabajadas * tarifa;
            Console.WriteLine("El salario del trabajador es: " + salario);
            Console.ReadLine();
        }
    }
}