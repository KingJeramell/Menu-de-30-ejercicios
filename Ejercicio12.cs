using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio12
    {
        public static void Ejecutar()
        {
            int x, numero, positivos, negativos, pares, impares;
            pares = 0;
            impares = 0;
            positivos = 0;
            negativos = 0;
            for (x = 1; x <= 50; x = x + 1)
            {
                Console.Write("ingrese {0}º numero: ", x);
                numero = int.Parse(Console.ReadLine());
                if (numero % 2 == 0)
                {
                    pares = pares + 1;
                }
                else
                {
                    impares = impares + 1;
                }
                if (numero > 0)
                {
                    positivos = positivos + 1;
                }
                else
                {
                    negativos = negativos + 1;
                }
            }
            Console.WriteLine(" ");
            Console.WriteLine("la cantidad de numeros pares es: " + pares);
            Console.WriteLine("la cantidad de numeros impares es: " + impares);
            Console.WriteLine("la cantidad de numeros negativos es: " + negativos);
            Console.WriteLine("la cantidad de numeros positivos es: " + positivos);
            Console.ReadLine();
            Console.ReadLine();
        }
    }
}

