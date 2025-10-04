using System;
using LibreriaMensajes;
using LibreriaInventario;

namespace InventarioTienda
{
    class Program
    {
        static void Main(string[] args)
        {
            Mensajes.Saludo();

            int opcion;
            do
            {
                Mensajes.MostrarMenu();
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Inventario.AgregarProducto();
                        break;
                    case 2:
                        Inventario.ConsultarProductos();
                        break;
                    case 3:
                        Inventario.ActualizarStock();
                        break;
                    case 4:
                        Inventario.EliminarProducto();
                        break;
                    case 5:
                        Mensajes.MostrarMensaje("Saliendo del sistema...");
                        break;
                    default:
                        Mensajes.MostrarMensaje("Opción no válida. Intente de nuevo.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}
