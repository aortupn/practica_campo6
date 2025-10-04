using System;

namespace LibreriaMensajes
{
    public class Mensajes
    {
        public static void MostrarMenu()
        {
            Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
            Console.WriteLine("1. Agregar producto al inventario");
            Console.WriteLine("2. Consultar productos disponibles");
            Console.WriteLine("3. Actualizar stock de un producto");
            Console.WriteLine("4. Eliminar producto");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
        }

        public static void MostrarMensaje(string texto)
        {
            Console.WriteLine(texto);
        }

        public static void Saludo()
        {
            Console.WriteLine("Bienvenido al Sistema de Gestión de Inventario de la Tienda");
        }
    }
}
