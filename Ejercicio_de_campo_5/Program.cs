using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_de_campo_5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            metodos.encabezado("Caso 1: Ventas - Integrante 1", ConsoleColor.Cyan);

            double precioOriginal = 100.0;
            double totalPagar; 

        
            metodos.CalcularVenta(precioOriginal, out totalPagar);

            Console.WriteLine($"Precio Base: S/. {precioOriginal}");
            Console.WriteLine($"Precio Final (con IGV): S/. {totalPagar}");
            Console.ReadKey();



            metodos.encabezado("Caso 2: Inventario - Integrante 2", ConsoleColor.Green);

            int stockdealmacen = 50;
            int pedido = 15;

            Console.WriteLine($"Stock antes del despacho: {stockdealmacen} unidades.");

            bool exito = metodos.ModificarStock(ref stockdealmacen, pedido);

            Console.WriteLine($"Se puedo despachar?: {exito}");
            Console.WriteLine($"Stock actualizado en almacen:{stockdealmacen} unidades. ");
            Console.ReadKey();


            metodos.encabezado("Caso 3: Finanzas - integrantes 3 ", ConsoleColor.Yellow);

            double missoles = 380.0;
            double tasacambio = 3.80;

            double dolares = metodos.tipodecambio(missoles, tasacambio);

                Console.WriteLine($"Soles a cambiar {missoles}");
                Console.WriteLine($"Resultado del cambio ${dolares:F2}");
                Console.ReadKey();

        }



    }



 }


