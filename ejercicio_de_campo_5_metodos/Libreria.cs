using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_de_campo_5_metodos
{
    internal class Libreria
    {
        // Recibe textos por valor para limpiar la consola y dibujar un diseño ordenado
        public static void encabesado(string modulo, string compañero)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine($" MODULO: {modulo.ToUpper()}");
            Console.WriteLine($" POR: {compañero.ToUpper()}");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();
        }
        // Usa 'ref' en el saldo para poder sumarle recargas o descontar el envío directamente en la memoria
        public static void validarPago(ref double saldo, double costo_de_envio)
        {
            // Bucle que se repite indefinidamente MIENTRAS el saldo actual sea menor al costo del delivery
            while (saldo < costo_de_envio)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Saldo insuficente: S/.{saldo:F2}. el envio cuesta: S/. {costo_de_envio:F2} ");
                Console.ResetColor();
                Console.WriteLine("¿Cuanto dinero desea recargar a su saldo?(S/.)");
                double cargar = double.Parse(Console.ReadLine());
                // Si el usuario ingresa un número positivo o cero, se procesa la recarga
                if (cargar >= 0)
                {
                    saldo += cargar;// Altera la variable original externa sumándole el nuevo depósito
                }
            }
            // Si el programa rompe el bucle 'while' significa que ya le alcanza el dinero
            saldo -= costo_de_envio;// Aplica el descuento final directo en la tarjeta del usuario
        }
        // Recibe el subtotal por valor y calcula obligatoriamente el total e IGV mediante variables 'out'
        public static void calcular_impuestos(double subtotal, out double total, out double igv)
        {
            igv = subtotal * 0.18;
            total=subtotal + igv;
        }

        // Modifica directamente las existencias de la tienda utilizando paso por referencia ('ref')
        public static bool venderproductos( ref int stock , int cantidad_perdida)
        {
            // Evaluación lógica: Verifica si el almacén puede cubrir la cantidad solicitada
            if (stock>= cantidad_perdida)
            {
                // Descuenta las unidades directamente de la variable del Main  
                stock -= cantidad_perdida;
                return true;// Retorna verdadero indicando que la operación de venta fue exitosa
            }
            return false;// Retorna verdadero indicando que la operación de venta fue exitosa


        }
        // Trabaja puramente con copias locales en memoria; no altera ninguna variable del Main directamente
        public static double aplicar_descuento(string cupon, double total)
        {
            // Valida si la cadena ingresada coincide exactamente con el cupón preferencial en mayúsculas
            if (cupon.ToUpper () == "PROFE20")
            {
                return total * 0.80;// Aplica un 20% de descuento directo y retorna el nuevo importe neto
            }

            return total;
        }
        // Recibe los datos finales informativos por valor para segmentar el pago del usuario
        public static double calcular_cuota(double total_final, int meses)
        {
            double interes = total_final * 0.10;// Calcula un recargo fijo por financiamiento del 10%
          // Suma el total con su interés y lo divide equitativamente entre los meses seleccionados
            return (total_final + interes)/meses;
        }

}
}