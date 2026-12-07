
using System;

namespace InventarioEscuela
{
    class Producto
    {
        // 1. Atributos privados

        private readonly string codigo;
        private string nombre;
        private decimal precio;
        private int existencia;

        // 2. Constructor

        public Producto(string codigo, string nombre, decimal precio, int existencia)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            if (precio <= 0)
                throw new ArgumentException("El precio debe ser mayor que cero.");

            if (existencia < 0)
                throw new ArgumentException("La existencia no puede ser negativa.");

            this.codigo = codigo;
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;
        }

        // 3. Propiedades

        public string Codigo
        {
            get { return codigo; }
        }

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    nombre = value;
                else
                    Console.WriteLine("Error: El nombre no puede estar vacío.");
            }
        }

        public decimal Precio
        {
            get { return precio; }
            set
            {
                if (value > 0)
                    precio = value;
                else
                    Console.WriteLine("Error: El precio debe ser mayor que cero.");
            }
        }

        public int Existencia
        {
            get { return existencia; }
            set
            {
                if (value >= 0)
                {
                    existencia = value;
                }
                else
                {
                    Console.WriteLine("Error: La existencia no puede ser negativa.");
                }
            }
        }

        // 4. Método para vender productos

        public void Vender(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Error: La cantidad debe ser mayor que cero.");
            }
            else if (cantidad > existencia)
            {
                Console.WriteLine("Error: No hay suficiente existencia.");
            }
            else
            {
                Existencia = existencia - cantidad;
                Console.WriteLine("Venta realizada correctamente.");
            }
        }

        // 5. Método para reabastecer

        public void Reabastecer(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Error: La cantidad debe ser mayor que cero.");
            }
            else
            {
                existencia += cantidad;
                Console.WriteLine("Producto reabastecido correctamente.");
            }
        }

        // 6. Método para mostrar información

        public void MostrarInformacion()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine("Código: " + Codigo);
            Console.WriteLine("Nombre: " + Nombre);
            Console.WriteLine("Precio: " + Precio);
            Console.WriteLine("Existencia: " + Existencia);
            Console.WriteLine("----------------------------");
        }
    }
}
