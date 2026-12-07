
using System;

namespace InventarioEscuela
{
    class Program
    {
        static void Main(string[] args)
        {
            // Registrar los tres productos

            Producto producto1 = CrearProducto(1);
            Producto producto2 = CrearProducto(2);
            Producto producto3 = CrearProducto(3);

            // Mostrar productos registrados

            Console.WriteLine("\n===== PRODUCTOS REGISTRADOS =====");

            producto1.MostrarInformacion();
            producto2.MostrarInformacion();
            producto3.MostrarInformacion();

            // Realizar ventas

            Console.WriteLine("\n===== VENTAS =====");

            VenderProducto(producto1);
            VenderProducto(producto2);
            VenderProducto(producto3);

            // Reabastecer productos

            Console.WriteLine("\n===== REABASTECIMIENTO =====");

            ReabastecerProducto(producto1);
            ReabastecerProducto(producto2);
            ReabastecerProducto(producto3);

            // Mostrar inventario actualizado

            Console.WriteLine("\n===== INVENTARIO ACTUALIZADO =====");

            producto1.MostrarInformacion();
            producto2.MostrarInformacion();
            producto3.MostrarInformacion();

            Console.WriteLine("\nPrograma finalizado.");
        }

        // Método para registrar productos

        static Producto CrearProducto(int numero)
        {
            Console.WriteLine("\n===== REGISTRAR PRODUCTO " + numero + " =====");

            // Solicitar código

            Console.Write("Ingrese el código: ");
            string codigo = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("Error: El código no puede estar vacío.");
                Console.Write("Ingrese nuevamente el código: ");
                codigo = Console.ReadLine();
            }

            // Solicitar nombre

            Console.Write("Ingrese el nombre: ");
            string nombre = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("Error: El nombre no puede estar vacío.");
                Console.Write("Ingrese nuevamente el nombre: ");
                nombre = Console.ReadLine();
            }

            // Solicitar precio

            decimal precio;

            Console.Write("Ingrese el precio: ");

            while (true)
            {
                string entradaPrecio = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entradaPrecio))
                {
                    Console.WriteLine("Error: El precio no puede estar vacío.");
                }
                else if (!decimal.TryParse(entradaPrecio, out precio))
                {
                    Console.WriteLine("Error: Debe ingresar un número válido.");
                }
                else if (precio <= 0)
                {
                    Console.WriteLine("Error: El precio debe ser mayor que cero.");
                }
                else
                {
                    break;
                }

                Console.Write("Ingrese nuevamente el precio: ");
            }

            // Solicitar existencia

            int existencia;

            Console.Write("Ingrese la existencia: ");

            while (!int.TryParse(Console.ReadLine(), out existencia) || existencia < 0)
            {
                Console.WriteLine("Error: La existencia no puede estar vacía ni ser negativa.");
                Console.Write("Ingrese nuevamente la existencia: ");
            }

            // Crear objeto

            return new Producto(codigo, nombre, precio, existencia);
        }

        // Método para solicitar cantidades

        static int SolicitarCantidad(string mensaje)
        {
            int cantidad;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
            {
                Console.WriteLine("Error: Ingrese una cantidad mayor que cero.");
                Console.Write(mensaje);
            }

            return cantidad;
        }

        // Método para vender productos

        static void VenderProducto(Producto producto)
        {
            Console.WriteLine("\nProducto: " + producto.Nombre);

            int cantidad = SolicitarCantidad("¿Cuántas unidades desea vender? ");

            while (cantidad > producto.Existencia)
            {
                Console.WriteLine("Error: No hay suficientes unidades disponibles.");
                Console.WriteLine("Existencia actual: " + producto.Existencia);

                cantidad = SolicitarCantidad("Ingrese otra cantidad: ");
            }

            producto.Vender(cantidad);
        }

        // Método para reabastecer productos

        static void ReabastecerProducto(Producto producto)
        {
            Console.WriteLine("\nProducto: " + producto.Nombre);

            int cantidad = SolicitarCantidad("¿Cuántas unidades desea agregar? ");

            producto.Reabastecer(cantidad);
        }
    }
}
