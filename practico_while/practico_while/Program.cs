using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace practico_while
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random A = new Random();
            int contador = 0, aleatorio = A.Next(1,10);
            Console.WriteLine("ingrese numero de intentos :");
            int intentos = int.Parse(Console.ReadLine());
            
           
            do
            {
                Console.WriteLine("ingrese un numero: ");
                int numero = int.Parse(Console.ReadLine());
                if (numero == aleatorio)
                {
                    Console.Beep(3000,500);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("Adivinado");
                    Thread.Sleep(1000);
                    Console.Clear();
                    Console.ResetColor();
                    Console.Beep(3000, 500);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.WriteLine("Adivinado");
                    Thread.Sleep(1000);
                    Console.Beep(3000, 500);

                    Console.ResetColor();
                    break;
                }
                else 
                {
                    Console.WriteLine("sigue intentando");
                    if (numero > aleatorio)
                    {
                        Console.WriteLine(" el numero es menor");
                    }
                    else
                    {

                        Console.WriteLine("El numero es mayor");
                    }



                }



                contador++;


            } while (contador<intentos);

            Console.WriteLine("El numero generado fue: " + aleatorio);


        }
    }
}
