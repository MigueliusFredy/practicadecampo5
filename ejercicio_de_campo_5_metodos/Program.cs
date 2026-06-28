using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_de_campo_5_metodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio_base; // Almacena el costo bruto ingresado para el producto
            int pedido;
            double miSaldo;
            double costoEnvio;
            int meses;


            // modulo 1 - integrante: DERYAM SANTOS (Venta y Gestión de Stock con 'ref'
            //llamamos al metodo de encbesado
            Libreria.encabesado("Venta y inventario", "Deryam Santos");
            
            int stockDispon = 10;//stock incial 
            Console.WriteLine($"Stock actual de laptops: {stockDispon} unidades");
            Console.WriteLine("¿Cuantas laptos deseas comprarel cliente?:");
            // Validación de entrada: TryParse asegura que el dato ingresado sea un número entero válido
            if (!int.TryParse( Console.ReadLine(),out pedido))
            {
                Console.WriteLine("ingrese biendo los datos");
                return;
            }
            // Llamada al método por referencia
            bool exito_venta = Libreria.venderproductos(ref stockDispon , pedido);
            // Estructura condicional que evalúa si la biblioteca autorizó la transacción por stock
            if (!exito_venta)
            {
                Console.WriteLine("Lo siento , no hay suficiente stock. fin de la simulacion");
                Console.ReadKey();
                return;
            }
            // Si la venta se aprobó, muestra el nuevo stock alterado directamente por el parámetro 'ref'
            Console.WriteLine($"¡Venta aprobada! quedan {stockDispon} unidades en la tienda");
            Console.ReadKey();

            // Modulo 2 - Integrante: JEAN FRANCO (Cálculo de Impuestos con 'out')
            Libreria.encabesado("Calculo de Impuestos", "Jean Franco");
            Console.WriteLine("Ingrese el precio base de producto vendido(S/.): ");
            // Validación de entrada: TryParse asegura que el dato ingresado sea un número double válido
            if (!double.TryParse(Console.ReadLine(), out precio_base))
            {
                Console.WriteLine("ingrese biendo los datos");
                return;
            }
            // Variables vacías declaradas localmente. El método 'out' está obligado a asignarles un valor
            double igv_calculado, total_calculado;
            // Invocación pasándole el precio por valor y las variables tributarias por referencia de salida
            Libreria.calcular_impuestos(precio_base, out total_calculado, out igv_calculado);
           //Impresión en pantalla de los datos financieros calculados y devueltos desde la biblioteca
            Console.WriteLine($"subtotal: S/. {precio_base:F2}");
            Console.WriteLine($"Igv (18%): S/. {igv_calculado:F2}");
            Console.WriteLine($"Total con impuestos: S/. {total_calculado:F2}");
            Console.ReadKey();


            // Modulo 3 - Integrante: DANIELA GRANDA (Descuentos por Valor)
            Libreria.encabesado("Cupones de Descuento", "Daniela Granda");
            Console.Write("Ingrese su cupón de descuento (Si no tiene, presione Enter): ");
            string codigoCupon=Console.ReadLine();// Lee la cadena de texto con el código del cupón
            // Paso por valor puro: Se mandan copias de las variables. No modifican nada en el Main
            double total_con_descuento = Libreria.aplicar_descuento(codigoCupon, total_calculado);
            Console.WriteLine("FELICIDIDAES CUPON DE DESCUENTO ACEPTADO");
            Console.WriteLine($"Monto final de la compra: S/. {total_con_descuento:F2}");
            Console.ReadKey();

            Libreria.encabesado("Cobro de Envío a Domicilio", "Miguelius");
            Console.Write("Ingrese el saldo actual de su monedero virtual (S/.): ");
            // Validación de entrada: TryParse asegura que el dato ingresado sea un número double válido
            if (!double.TryParse(Console.ReadLine(), out miSaldo))
            {
                Console.WriteLine("ingrese biendo los datos");
                return;
            }
            Console.Write("Ingrese el costo del envío para su zona (S/.): ");
            // Validación de entrada: TryParse asegura que el dato ingresado sea un número double válido
            if (!double.TryParse(Console.ReadLine(), out costoEnvio))
            {
                Console.WriteLine("ingrese biendo los datos");
                return;
            }        
            // Invocación por referencia. Si no alcanza el dinero, el método pedirá recargas hasta cobrar el costo de envío
            Libreria.validarPago(ref miSaldo, costoEnvio);
            // Muestra los resultados en color verde si el cobro se completó correctamente
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"--> Pago de envío exitoso. Su saldo restante es: S/. {miSaldo:F2}");
            Console.ResetColor();
            Console.ReadKey();


            Libreria.encabesado("Simulador de Cuotas", "Jose Mantari");
            double totalAbsoluto = total_con_descuento; // Suma de compra
            Console.Write("¿En cuántos meses desea financiar el pago total?: ");
            // Validación de entrada: TryParse asegura que el dato ingresado sea un número entero válido
            if (!int.TryParse(Console.ReadLine(), out meses))
            {
                Console.WriteLine("ingrese biendo los datos");
                return;
            }
            // Paso por valor puro: Calcula la mensualidad basándose en copias informativas de los datos
            double cuotaMensual = Libreria.calcular_cuota(totalAbsoluto, meses);
            Console.WriteLine($"Su cuota fija mensual (con 10% interés) será de: S/. {cuotaMensual:F2}");
            // Mensaje de cierre del sistema integrado modular
            Console.WriteLine("\nProceso terminado. Presione una tecla para salir.");
            Console.ReadKey();
        }
}
}
