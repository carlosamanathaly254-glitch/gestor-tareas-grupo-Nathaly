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
            int prioridad = 0;
            while (prioridad < 1 || prioridad > 3)
            {
                Console.Write("Prioridad (1 a 3): ");
                if (!int.TryParse(Console.ReadLine(), out prioridad) || prioridad < 1 || prioridad > 3)
                {
                    Console.WriteLine("Debe ser un número entre 1 y 3.");
                    prioridad = 0;
                }
            }

            nombres.Add(nombre.Trim());
            prioridades.Add(prioridad);
            completadas.Add(false);

            Console.WriteLine("Tarea agregada.");
        }

        public static void ListarTareas()
        {
            if (nombres.Count == 0)
            {
                Console.WriteLine("No hay tareas.");
                return;
            }

            List<int> orden = ObtenerIndicesOrdenados();
            Console.WriteLine("\n--- TAREAS (POR PRIORIDAD) ---");
            for (int i = 0; i < orden.Count; i++)
            {
                int idx = orden[i];
                string estado = completadas[idx] ? "[Hecha]" : "[Pendiente]";
                Console.WriteLine($"{i + 1}. {estado} {nombres[idx]} (Prioridad: {prioridades[idx]})");
            }

            for (int i = 0; i < orden.Count; i++)
            {
                int idx = orden[i];
                string estado = completadas[idx] ? "Hecha" : "Pendiente";
                Console.WriteLine($"{i + 1}. [{estado}] {nombres[idx]} (Prioridad: {prioridades[idx]})");
            }

            Console.Write("Número de tarea a marcar como hecha: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= orden.Count)
            {
                completadas[orden[num - 1]] = true;
                Console.WriteLine("Tarea marcada como hecha.");
            }
            else
            {
                Console.WriteLine("Número no válido.");
            }
        }

        public static void Salir()
        {
            return;
        }

        public static void MarcarComoHecha()
        {
            if (nombres.Count == 0)
            {
                Console.WriteLine("No hay tareas para marcar.");
                return;
            }

            List<int> orden = ObtenerIndicesOrdenados();
        }
      
        public static void EliminarTarea()
        {
            if (nombres.Count == 0)
            {
                Console.WriteLine("No hay tareas para eliminar.");
                return;
            }
            List<int> orden = ObtenerIndicesOrdenados();
            for (int i = 0; i < orden.Count; i++)
            {
                int idx = orden[i];
                string estado = completadas[idx] ? "Hecha" : "Pendiente";
                Console.WriteLine($"{i + 1}. [{estado}] {nombres[idx]} (Prioridad: {prioridades[idx]})");
            }

            Console.Write("Número de tarea a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= orden.Count)
            {
                int idxReal = orden[num - 1];
                nombres.RemoveAt(idxReal);
                prioridades.RemoveAt(idxReal);
                completadas.RemoveAt(idxReal);
                Console.WriteLine("Tarea eliminada.");
            }
            else
            {
                Console.WriteLine("Número no válido.");
            }
        }
    }

}

    }

    
}
    }
}

