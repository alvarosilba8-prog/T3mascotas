using System;
using MASCOTAT3;

namespace MASCOTAT3
{
    class Program
    {
        static void Main(string[] args)
        {
            MascotasManager manager = new MascotasManager();
            bool ejecutando = true;

            // Ingreso inicial de 'n' elementos
            Console.Write("N elementos iniciales: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            {
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Nombre animal #{i + 1}: ");
                    string nombre = Console.ReadLine();
                    manager.InsertarMascota(nombre);
                }
            }

            // Bucle del menú
            while (ejecutando)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("[1] Insertar");
                Console.WriteLine("[2] Mostrar");
                Console.WriteLine("[3] Ordenar (Burbuja)");
                Console.WriteLine("[4] Salir");
                Console.Write("Opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Nombre mascota: ");
                        manager.InsertarMascota(Console.ReadLine());
                        break;
                    case "2":
                        manager.MostrarMascotas();
                        break;
                    case "3":
                        manager.OrdenarBurbuja();
                        manager.MostrarMascotas();
                        break;
                    case "4":
                        Console.WriteLine("-> Saliendo.");
                        ejecutando = false;
                        break;
                    default:
                        Console.WriteLine("-> Opción inválida.");
                        break;
                }
            }
        }
    }
}