using System;
using System.Collections.Generic;

namespace GestorTareasSimple
{
    public class Program
    {
        public static List<string> nombres = new List<string>();
        public static List<int> prioridades = new List<int>();
        public static List<bool> completadas = new List<bool>();
        public static void Main(string[] args)
        {
            
            int opcion = 0;

            while (opcion != 5)
            {
                Console.WriteLine("\n============= MENÚ DE TAREAS ============");
                Console.WriteLine("           1. Agregar tarea");
                Console.WriteLine("           2. Listar tareas");
                Console.WriteLine("           3. Marcar como hecha");
                Console.WriteLine("           4. Eliminar tarea");
                Console.WriteLine("           5. Salir");
                Console.Write("               Elige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingresa un número válido.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        AgregarTarea();
                        break;
                    case 2:
                        ListarTareas();
                        break;
                    case 3:
                        MarcarComoHecha();
                        break;
                    case 4:
                        EliminarTarea();
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
                
            }
        }

        public static void AgregarTarea()
        {
            Console.Write("Nombre de la tarea: ");
            string? nombre = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }
        }
    }
}
