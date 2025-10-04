using System;
using LibreriaMensajes;

namespace LibreriaInventario
{
    public class Inventario
    {
        static string[] codigos = new string[10];
        static string[] nombres = new string[10];
        static int[] stocks = new int[10];
        static int contador = 0;

        public static int BuscarProducto(string codigo)
        {
            for (int i = 0; i < contador; i++)
            {
                if (codigos[i] == codigo)
                    return i;
            }
            return -1;
        }

        public static void AgregarProducto()
        {
            if (contador >= 10)
            {
                Mensajes.MostrarMensaje("Inventario lleno. No se pueden agregar más productos.");
                return;
            }

            Console.Write("Ingrese código del producto: ");
            string codigo = Console.ReadLine();

            if (BuscarProducto(codigo) != -1)
            {
                Mensajes.MostrarMensaje("El producto ya existe.");
                return;
            }

            Console.Write("Ingrese nombre del producto: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese stock inicial: ");
            int stock = int.Parse(Console.ReadLine());

            codigos[contador] = codigo;
            nombres[contador] = nombre;
            stocks[contador] = stock;
            contador++;

            Mensajes.MostrarMensaje("Producto agregado correctamente.");
        }

        public static void ConsultarProductos()
        {
            if (contador == 0)
            {
                Mensajes.MostrarMensaje("No hay productos registrados.");
                return;
            }

            Console.WriteLine("\n=== LISTA DE PRODUCTOS ===");
            for (int i = 0; i < contador; i++)
            {
                Console.WriteLine($"{i + 1}. Código: {codigos[i]}, Nombre: {nombres[i]}, Stock: {stocks[i]}");
            }
        }

        public static void ActualizarStock()
        {
            Console.Write("Ingrese código del producto a actualizar: ");
            string codigo = Console.ReadLine();

            int pos = BuscarProducto(codigo);
            if (pos == -1)
            {
                Mensajes.MostrarMensaje("Producto no encontrado.");
                return;
            }

            Console.Write($"Stock actual ({stocks[pos]}). Ingrese nuevo stock: ");
            int nuevoStock = int.Parse(Console.ReadLine());

            ActualizarStockRef(ref stocks[pos], nuevoStock);

            Mensajes.MostrarMensaje("Stock actualizado correctamente.");
        }

        private static void ActualizarStockRef(ref int stockActual, int nuevoValor)
        {
            stockActual = nuevoValor;
        }

        public static int ContarProductos()
        {
            return contador;
        }

        public static void EliminarProducto()
        {
            Console.Write("Ingrese código del producto a eliminar: ");
            string codigo = Console.ReadLine();

            int pos = BuscarProducto(codigo);
            if (pos == -1)
            {
                Mensajes.MostrarMensaje("Producto no encontrado.");
                return;
            }

            for (int i = pos; i < contador - 1; i++)
            {
                codigos[i] = codigos[i + 1];
                nombres[i] = nombres[i + 1];
                stocks[i] = stocks[i + 1];
            }

            contador--;
            Mensajes.MostrarMensaje("Producto eliminado correctamente.");
        }
    }
}
