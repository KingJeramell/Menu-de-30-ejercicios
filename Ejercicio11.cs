using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Ejercicio11
    {
        public static void Ejecutar()
        {
            double precio, numeroarticulos, precioventa, descuento, preciobruto,
iva, totalpagar;
            Console.Write("ingrese el precio: ");
            precio = double.Parse(Console.ReadLine());
            Console.Write("ingrese numero de articulos: ");
            numeroarticulos = double.Parse(Console.ReadLine());
            precioventa = precio * numeroarticulos;
            iva = Math.Round(precioventa * 0.15, 2);
            preciobruto = precioventa + iva;
            if (preciobruto >= 50)
            {
                descuento = Math.Round((preciobruto * 5) / 100, 2);
            }
            else
            {
                descuento = 0;
            }
            totalpagar = preciobruto - descuento;
            Console.WriteLine(" ");
            Console.WriteLine(" Datos de la factura ");
            Console.WriteLine(" ");
            Console.WriteLine(" Precio de venta : " + precioventa);
            Console.WriteLine(" Impuesto sobre el valor añadido (IVA) es: " + iva);
            Console.WriteLine(" Precio bruto es : " + preciobruto);
            Console.WriteLine(" Descuento es : " + descuento);
            Console.WriteLine(" Total a pagar: " + totalpagar);
            Console.ReadLine();
        }
    }
}