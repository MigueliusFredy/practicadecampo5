using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercico_de_campo_5_2
{
    internal class libreria
    {


        public static void encabesado (string texto, ConsoleColor color)
        {
            Console.Clear ();
            Console.WriteLine("============================");
            Console.WriteLine($"   {texto.ToUpper()}");
            Console.WriteLine("============================");
            Console.ResetColor ();
            Console.ReadKey ();
        }

        public static bool pagarpasaje(ref double saldo_de_tarjeta,double costopasaje )
        {
            if(saldo_de_tarjeta >= costopasaje)
            {
                saldo_de_tarjeta = saldo_de_tarjeta - costopasaje;

                return true;
            }
            else
            {
                return false;
            }


        }

        
          public static void recargarse(ref double saldo_tarjeta)
        {
            double deposito;
            Console.WriteLine("\n [DIRIJASE A LA MAQUIONA DE RECARGAS]");
            Console.WriteLine("¿cuando dinero desea depositar?(S/.) : ");

            if (double.TryParse(Console.ReadLine(),out deposito) || deposito > 0 )
            {
                saldo_tarjeta += deposito;
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("\n RECARGA EXITOSA! NUEVO SALDO DISPONIBLE");
                Console.ResetColor();
                Console.WriteLine("-------------------------------------");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n Monto inválido. Intente nuevamente.");
                Console.ResetColor();
            }
        }

        




}
}
