using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio30
    {
        public static void Ejecutar()
        {
            string c1, c2, c3, c4, c5;
            //la clave correcta es c1"tienes" c2"que ser" c3"invitado" c4"para" c5"ingresar"
            Console.Write("ingrese primera clave: ");
            c1 = Console.ReadLine();
            if (c1 != "tienes")
            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            else
            {
            Console.Write("ingrese segunda clave: ");
            c2 = Console.ReadLine();
            if (c2 != "que ser")
            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            else
            {
            Console.Write("ingrese tercera clave: ");
            c3 = Console.ReadLine();
            if (c3 != "invitado")
            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            else
            { 
            Console.Write("ingrese cuarta clave: ");
            c4 = Console.ReadLine();
            if (c4 != "para")
            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            else
            {
            Console.Write("ingrese quinta clave: ");
            c5 = Console.ReadLine();
            if (c5 != "ingresar")
            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            else
            {
            Console.WriteLine("");
            Console.WriteLine("BIENVENIDO A LA FIESTA");
                            }
                        }
                    }
                }
            }
            Console.ReadLine();
        }
    }
}
