using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public class Libro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Año { get; set; }

    public override string ToString()
    {
        return $"\"{Titulo}\" de {Autor} ({Año})";
    }
}

class Program
{
    static HashSet<string> isbnSet = new HashSet<string>();
    static Dictionary<string, Libro> biblioteca = new Dictionary<string, Libro>();

    static void Main()
    {
        Console.WriteLine("=== Gestor de Biblioteca - Conjuntos y Mapas (HashSet + Dictionary) ===");
        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1": AgregarLibro(); break;
                case "2": ConsultarLibro(); break;
                case "3": EliminarLibro(); break;
                case "4": ListarBiblioteca(); break;
                case "5": Benchmark(); break;
                case "6": salir = true; break;
                default: Console.WriteLine("Opción inválida."); break;
            }
            Console.WriteLine();
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("1. Agregar Libro");
        Console.WriteLine("2. Consultar Libro por ISBN");
        Console.WriteLine("3. Eliminar Libro");
        Console.WriteLine("4. Listar Todos");
        Console.WriteLine("5. Benchmark (Eficiencia)");
        Console.WriteLine("6. Salir");
        Console.Write("Elija: ");
    }

    static void AgregarLibro()
    {
        Console.Write("ISBN: ");
        string isbn = Console.ReadLine().Trim();
        if (isbnSet.Contains(isbn))
        {
            Console.WriteLine("❌ ISBN duplicado (HashSet detectó).");
            return;
        }

        Libro libro = new Libro();
        Console.Write("Título: ");
        libro.Titulo = Console.ReadLine();
        Console.Write("Autor: ");
        libro.Autor = Console.ReadLine();
        Console.Write("Año: ");
        libro.Año = int.Parse(Console.ReadLine());

        isbnSet.Add(isbn);  // O(1) - Conjunto para unicidad
        biblioteca[isbn] = libro;  // O(1) - Mapa para detalles
        Console.WriteLine("✅ Libro agregado.");
    }

    static void ConsultarLibro()
    {
        Console.Write("ISBN: ");
        string isbn = Console.ReadLine().Trim();
        if (biblioteca.TryGetValue(isbn, out Libro libro))
        {
            Console.WriteLine($"📖 {libro}");
        }
        else
        {
            Console.WriteLine("❌ Libro no encontrado.");
        }
    }

    static void EliminarLibro()
    {
        Console.Write("ISBN: ");
        string isbn = Console.ReadLine().Trim();
        if (biblioteca.Remove(isbn) && isbnSet.Remove(isbn))
        {
            Console.WriteLine("✅ Libro eliminado.");
        }
        else
        {
            Console.WriteLine("❌ No encontrado.");
        }
    }

    static void ListarBiblioteca()
    {
        Console.WriteLine($"Total libros: {biblioteca.Count}");
        foreach (var kvp in biblioteca.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
    }

    static void Benchmark()
    {
        // Simular 1000 operaciones
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < 1000; i++)
        {
            string isbnTest = $"TEST{i}";
            isbnSet.Add(isbnTest);
            isbnSet.Contains(isbnTest);
        }
        sw.Stop();
        Console.WriteLine($"⏱️ HashSet 1000 ops: {sw.ElapsedMilliseconds} ms");

        sw.Restart();
        for (int i = 0; i < 1000; i++)
        {
            string isbnTest = $"TEST{i}";
            biblioteca.TryGetValue(isbnTest, out _);
        }
        sw.Stop();
        Console.WriteLine($"⏱️ Dictionary 1000 lookups: {sw.ElapsedMilliseconds} ms");
    }
}
