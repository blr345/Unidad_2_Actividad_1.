using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int cantidad = 0;

        // Validar cantidad de personas
        while (true)
        {
            Console.Write("Ingrese la cantidad de personas: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out cantidad) && cantidad >= 1)
            {
                break;
            }
            else
            {
                Console.WriteLine("Valor inválido. Intente nuevamente.\n");
            }
        }

        // Listas para guardar datos
        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Pedir datos
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nPersona #{i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            int edad;
            while (true)
            {
                Console.Write("Edad: ");
                string entradaEdad = Console.ReadLine();

                if (int.TryParse(entradaEdad, out edad))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Edad inválida. Intente nuevamente.");
                }
            }

            edades.Add(edad);
        }

        // Caso especial: una sola persona
        if (cantidad == 1)
        {
            Console.WriteLine("\nResultado:");
            Console.WriteLine($"Nombre: {nombres[0]}");

            if (edades[0] >= 18)
                Console.WriteLine("Es mayor de edad.");
            else
                Console.WriteLine("Es menor de edad.");
        }
        else
        {
            // Lista general
            Console.WriteLine("\nLista General:");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }

            // Clasificación
            List<string> mayores = new List<string>();
            List<string> menores = new List<string>();

            for (int i = 0; i < cantidad; i++)
            {
                if (edades[i] >= 18)
                {
                    mayores.Add($"{nombres[i]} - {edades[i]} años");
                }
                else
                {
                    menores.Add($"{nombres[i]} - {edades[i]} años");
                }
            }

            // Mostrar solo listas con datos
            if (mayores.Count > 0)
            {
                Console.WriteLine("\nMayores de edad:");
                foreach (var persona in mayores)
                {
                    Console.WriteLine(persona);
                }
            }

            if (menores.Count > 0)
            {
                Console.WriteLine("\nMenores de edad:");
                foreach (var persona in menores)
                {
                    Console.WriteLine(persona);
                }
            }
        }

        Console.WriteLine("\nPrograma finalizado.");
        Console.ReadKey();
    }
}
