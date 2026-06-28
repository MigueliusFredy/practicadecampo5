using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercico_de_campo_5_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            libreria.encabesado("Vista a saldo de pasaje", ConsoleColor.Magenta);

            double saldooriginal;
            double preciopasaje;

            Console.WriteLine("ingrese el saldo actual de su tarjeta (S/.): ");
            if (!double.TryParse(Console.ReadLine(), out saldooriginal))
            {
                Console.WriteLine("Dato incorreto");
            }

            Console.WriteLine("Ingrese el precio del pasaje hoy (S/.): ");
            if (!double.TryParse(Console.ReadLine(), out preciopasaje))
            {
                Console.WriteLine("Dato incorreto");
            }

            Console.WriteLine("\n-------------------------------------");
            Console.WriteLine("Aproximandose al torniquete del metropolitano");
            Console.WriteLine("Presione cualquier tecla para validar ");
            Console.ReadKey ();
            Console.WriteLine();


            bool primerintento = libreria.pagarpasaje(ref saldooriginal, preciopasaje);

            while (!primerintento) {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("--> ¡ACCESO DENEGADO! Saldo insuficiente. ");
                Console.ResetColor();
                Console.WriteLine($" Saldo actual: S/. {saldooriginal:F2} | Se necesitan: S/. {preciopasaje:F2} ");
                Console.WriteLine("-------------------------------------");

                libreria.recargarse(ref saldooriginal);

                Console.WriteLine("\nVolviendo a pasar la tarjeta por el torniquete...");
                
                primerintento = libreria.pagarpasaje(ref saldooriginal, preciopasaje);

            }
            
             Console.ForegroundColor=ConsoleColor.Green;
                Console.WriteLine("--> ¡ACCESO PERMITIDO! disfrute su viaje. ");
                Console.ResetColor();
                Console.WriteLine($" Saldo restante es su tarjeta es: S/.{saldooriginal:F2} ");
                

            Console.WriteLine("\nPresione cualquier tecla para cerrar la simulación...");
            Console.ReadKey();



        }
    }


}
    

