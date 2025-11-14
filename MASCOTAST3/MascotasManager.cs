using System;
using System.Collections.Generic;

namespace MASCOTAT3
{
    public class MascotasManager
    {
        private List<string> animales = new List<string>();

        // Metodo 1: Insertar
        public void InsertarMascota(string nombre)
        {
            animales.Add(nombre);
            Console.WriteLine($"-> '{nombre}' insertado.");
        }

        // Metodo 2: Mostrar
        public void MostrarMascotas()
        {
            if (animales.Count == 0)
            {
                Console.WriteLine("-> Lista vacía.");
                return;
            }

            Console.WriteLine("\n--- LISTA ---");
            for (int i = 0; i < animales.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {animales[i]}");
            }
            Console.WriteLine("-------------");
        }

        // Metodo 3: Ordenar (Burbuja)
        public void OrdenarBurbuja()
        {
            int n = animales.Count;
            if (n <= 1) return;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    // Comparación alfabética, ignora mayúsculas
                    if (string.Compare(animales[j], animales[j + 1], StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Intercambio
                        string temp = animales[j];
                        animales[j] = animales[j + 1];
                        animales[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("-> Arreglo ordenado.");
        }
    }
}