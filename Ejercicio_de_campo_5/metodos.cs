using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_de_campo_5
{
    internal class metodos
    {

      public static void encabezado (String titulo, ConsoleColor color)
        {
            Console.Clear ();
            Console.ForegroundColor = color;
            Console.WriteLine("=========================================");
            Console.WriteLine($" {titulo.ToUpper()}");
            Console.WriteLine("=========================================");
            Console.ResetColor ();
            Console.WriteLine();

        }

       public static void CalcularVenta(Double preciobase , out double preciofinal)
        {
            double igv= preciobase* 0.18;
            preciofinal= preciobase + igv;
        }

       public static bool ModificarStock(ref int stockActual, int cantidadDespacho)
        {
            if(stockActual >= cantidadDespacho)
            {
                stockActual-= cantidadDespacho;
                return true;
            }
            return false;
        }
        public static double tipodecambio(double soles,double tipocambio)
        {
           double cambio = soles / 3.40;
            return cambio;
        }

        


}
}
