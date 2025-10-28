using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_de_ejercicios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 0;

            do
            {
                MostrarMenu();

                string entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out op))
                {
                    Console.WriteLine("Entrada no válida. Intente de nuevo.");
                    continue;
                }

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Saliendo del programa");
                        break;
                    case 1:
                        Console.WriteLine("Has elegido el ejercicio 1 del menu");
                        Ejercicio1.Ejecutar();
                        break;
                    case 2:
                        Console.WriteLine("Has elegido el ejercicio 2 del menu");
                        Ejercicio2.Ejecutar();
                        break;
                    case 3:
                        Console.WriteLine("Has elegido el ejercicio 3 del menu");
                        Ejercicio3.Ejecutar();
                        break;
                    case 4:
                        Console.WriteLine("Has elegido el ejercicio 4 del menu");
                        Ejercicio4.Ejecutar();
                        break;
                    case 5:
                        Console.WriteLine("Has elegido el ejercicio 5 del menu");
                        Ejercicio5.Ejecutar();
                        break;
                    case 6:
                        Console.WriteLine("Has elegido el ejercicio 6 del menu");
                        Ejercicio6.Ejecutar();
                        break;
                    case 7:
                        Console.WriteLine("Has elegido el ejercicio 7 del menu");
                        Ejercicio7.Ejecutar();
                        break;
                    case 8:
                        Console.WriteLine("Has elegido el ejercicio 8 del menu");
                        Ejercicio8.Ejecutar();
                        break;
                    case 9:
                        Console.WriteLine("Has elegido el ejercicio 9 del menu");
                        Ejercicio9.Ejecutar();
                        break;
                    case 10:
                        Console.WriteLine("Has elegido el ejercicio 10 del menu");
                        Ejercicio10.Ejecutar();
                        break;
                    case 11:
                        Console.WriteLine("Has elegido el ejercicio 11 del menu");
                        Ejercicio11.Ejecutar();
                        break;
                    case 12:
                        Console.WriteLine("Has elegido el ejercicio 12 del menu");
                        Ejercicio12.Ejecutar();
                        break;
                     case 13:
                        Console.WriteLine("Has elegido el ejercicio 13 del menu");
                        Ejercicio13.Ejecutar();
                        break;
                     case 14:
                        Console.WriteLine("Has elegido el ejercicio 14 del menu");
                        Ejercicio14.Ejecutar();
                        break;
                        case 15:
                        Console.WriteLine("Has elegido el ejercicio 15 del menu");
                        Ejercicio15.Ejecutar();
                        break;
                     case 16:
                        Console.WriteLine("Has elegido el ejercicio 16 del menu");
                    Ejercicio16.Ejecutar();
                        break;
                        case 17:
                        Console.WriteLine("Has elegido el ejercicio 17 del menu");
                    Ejercicio17.Ejecutar();
                        break;
                     case 18:
                        Console.WriteLine("Has elegido el ejercicio 18 del menu");
                    Ejercicio18.Ejecutar();
                        break;
                     case 19:
                        Console.WriteLine("Has elegido el ejercicio 19 del menu");
                    Ejercicio19.Ejecutar();
                        break;
                     case 20:
                        Console.WriteLine("Has elegido el ejercicio 20 del menu");
                    Ejercicio20.Ejecutar();
                        break;
                    case 21:
                        Console.WriteLine("Has elegido el ejercicio 21 del menu");
                        Ejercicio21.Ejecutar();
                        break;
                    case 22:
                        Console.WriteLine("Has elegido el ejercicio 22 del menu");
                        Ejercicio22.Ejecutar();
                        break;
                    case 23:
                        Console.WriteLine("Has elegido el ejercicio 23 del menu");
                        Ejercicio23.Ejecutar();
                        break;
                    case 24:
                        Console.WriteLine("Has elegido el ejercicio 24 del menu");
                        Ejercicio24.Ejecutar();
                        break;
                    case 25:
                        Console.WriteLine("Has elegido el ejercicio 25 del menu");
                        Ejercicio25.Ejecutar();
                        break;
                    case 26:
                        Console.WriteLine("Has elegido el ejercicio 26 del menu");
                        Ejercicio26.Ejecutar();
                        break;
                    case 27: 
                        Console.WriteLine("Has elegido el ejercicio 27 del menu");
                        Ejercicio27.Ejecutar();
                        break;
                    case 28:
                        Console.WriteLine("Has elegido el ejercicio 28 del menu");
                        Ejercicio28.Ejecutar();
                        break;
                    case 29:
                        Console.WriteLine("Has elegido el ejercicio 29 del menu");
                        Ejercicio29.Ejecutar();
                        break;
                    case 30:
                       Console.WriteLine("Has elegido el ejercicio 30 del menu");
                       Ejercicio30.Ejecutar();
                       break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

            } while (op != 0);
        }

        public static void MostrarMenu()
        {
            Console.WriteLine("/////////////////Menu de 30 opciones de ejercicios\\\\\\\\\\\\\\\\\\\\\\\\");
            Console.WriteLine("1 - Ejercicio 1: Pago por horas de trabajo realizado");
            Console.WriteLine("2 - Ejercicio 2: Cálculo de Sueldo Neto y Descuento por Rangos Salariales");
            Console.WriteLine("3 - Ejercicio 3: Cálculo de Descuento Basado en el Monto de Compra");
            Console.WriteLine("4 - Ejercicio 4: Conversión de Segundos a Minutos y Segundos Restantes");
            Console.WriteLine("5 - Ejercicio 5: Conversión de Minutos a Días, Horas y Minutos");
            Console.WriteLine("6 - Ejercicio 6: Suma de los Primeros N Números Naturales");
            Console.WriteLine("7 - Ejercicio 7: Cálculo y Suma de Salarios de Múltiples Trabajadores (Usando Ciclos)");
            Console.WriteLine("8 - Ejercicio 8: Análisis Estadístico de Calificaciones Estudiantiles");
            Console.WriteLine("9 - Ejercicio 9: Análisis de Notas con Promedios y Conteos");
            Console.WriteLine("10 - Ejercicio 10: Suma de los Dígitos de un Número Entero");
            Console.WriteLine("11 - Ejercicio 11: Emisión de Factura con IVA y Descuento Condicional");
            Console.WriteLine("12 - Ejercicio 12: Análisis Estadístico de 50 Números (Pares, Impares, Signo)");
            Console.WriteLine("13 - Ejercicio 13: Cálculo del Factorial de un Número");
            Console.WriteLine("14 - Ejercicio 14: Cálculo de la Media Aritmética de 100 Números");
            Console.WriteLine("15 - Ejercicio 15: Suma y Producto de Números Pares en un Rango");
            Console.WriteLine("16 - Ejercicio 16: Captura y Reporte de la Primera Vocal");
            Console.WriteLine("16 - Ejercicio 17: Determinar si un Número tiene Parte Fraccionaria ");
            Console.WriteLine("18 - Ejercicio 18: Cálculo de Soluciones de la Ecuación Cuadrática (incluyendo Imaginarias)");
            Console.WriteLine("19 - Ejercicio 19: Operaciones Aritméticas Repetitivas (10 Procesos) ");
            Console.WriteLine("20 - Ejercicio 20: Cálculo Repetitivo de Cubo y Raíz Cuadrada (Finaliza con 0) ");
            Console.WriteLine("21 - Ejercicio 21:Operaciones Aritméticas Repetitivas (Finaliza si el Primer Número es Cero) ");
            Console.WriteLine("22 - Ejercicio 22: Cálculo del Área de un Triángulo Cualquiera (Lados Ingresados) ");
            Console.WriteLine("23 - Ejercicio 23: Cálculo de la Hipotenusa (Teorema de Pitágoras)");
            Console.WriteLine("24 - Ejercicio 24: Cálculo de Longitud, Área y Volumen a partir del Radio (Círculo/Esfera)");
            Console.WriteLine("25 - Ejercicio 25: Cálculo de Pagos Netos con Descuento del 15% (130 Consumos)");
            Console.WriteLine("26 - Ejercicio 26: Cálculo de la Suma de los $n$ Primeros Números Enteros (Desde 8)");
            Console.WriteLine("27 - Ejercicio 27: Cálculo de Egresos y Saldo de Caja (Finaliza con Egreso -1)");
            Console.WriteLine("28 - Ejercicio 28: Cálculo de Promedio de Notas con Determinación de Aprobado/Desaprobado");
            Console.WriteLine("29 - Ejercicio 29: Clasificación de Personas por Deporte Practicado");
            Console.WriteLine("30 - Ejercicio 30: Sistema de Acceso con Múltiples Claves (Fiesta de Braulio)");
            Console.WriteLine("Ingrese el número del ejercicio que desea ejecutar (0 para salir): ");
        }
    }
}
