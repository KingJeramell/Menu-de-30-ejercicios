using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio10
    { 
        public static void Ejecutar()
        {
            int numero, suma, residuo;
            suma = 0;
            Console.WriteLine("ingresar un numero");
            numero = int.Parse(Console.ReadLine());
            do
            {
                residuo = numero % 10;
                suma = suma + residuo;
                numero = (numero - (numero % 10)) / 10;
            }
            while (numero != 0);
            {
                Console.WriteLine("");
                Console.WriteLine("la suma es de los digitos es: {0} ", suma);
            }
            Console.ReadLine();
        }
    
    }
}
