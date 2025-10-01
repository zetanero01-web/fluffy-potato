using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practico2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Console.WriteLine("Ingrese la cantidad a generar");
            int cantidad=int.Parse(Console.ReadLine());
            int contador = 0;
            int mayor = 0;
            do
            {
                int edad=rnd.Next(1,90);
                Console.Write(edad + ": ");
                for (int i = 0; i < edad; i++)
                {
                    Console.Write("*" );
                    if (edad > mayor)
                    {
                        mayor == edad;

                    }
                }
                Console.WriteLine();
                contador++;
            } while (contador<cantidad);
            Console.WriteLine(" la mayor edad es: "+mayor);




        }
    }
}
