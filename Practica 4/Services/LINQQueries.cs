using Practica_4.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Practica_4.Services
{
    internal class LINQQueries
    {
        public static void Ejecutar(List<Producto> productos) 
        {

            // ==================== Consultas basicas ===========================

            var q1 = productos;

            var q2 = productos.Select(p => p.Nombre);

            var q3 = productos.Where(p => p.Precio > 500);

            var q4 = productos.Where(p => p.Stock < 10);

            var q5 = productos.Where(p => p.Categoria == "Electronica");

            var q6 = productos.Where(p => p.Nombre.StartsWith("L"));

            var q7 = productos.Where(p => p.Precio >= 100 && p.Precio <= 500);

            var q8 = productos.OrderBy(p => p.Precio);

            var q9 = productos.OrderByDescending(p => p.Precio);

            var q10 = productos.OrderBy(p => p.Nombre);

            var q11 = productos.OrderByDescending(p => p.Stock);


            // ==================== Agregados ===========================

            var q12 = productos.OrderByDescending(p => p.Precio).Take(5);

            var q13 = productos.OrderBy(p => p.Stock).Take(10);

            var q14 = productos.Count();

            var q15 = productos.Sum(p => p.Precio);

            var q16 = productos.Average(p => p.Precio);

            var q17 = productos.OrderByDescending(p => p.Precio).First();

            var q18 = productos.OrderBy(p => p.Precio).First();

            var q19 = productos.Any(p => p.Precio > 1000);

            var q20 = productos.All(p => p.Stock > 5);

            var q21 = productos.Count(p => p.Categoria == "Audio");


            // ==================== Agrupaciones ===========================

            var q22 = productos.GroupBy(p => p.Categoria);

            var q23 = productos
                .GroupBy(p => p.Categoria)
                .OrderByDescending(g => g.Count())
                .First().Key;

            var q24 = productos.Sum(p => p.Stock);


            // ==================== Avanzados ===========================

            var q25 = productos.OrderByDescending(p => p.Nombre.Length).First();

            var q26 = productos.OrderBy(p => p.Descripcion.Length).First();

            var q27 = productos.Where(p => p.Descripcion.Contains("pantalla"));

            var q28 = productos
                .Where(p => p.Categoria == "Almacenamiento")
                .Average(p => p.Stock);

            var q29 = productos.Where(p => p.FechaCreacion.Date == new DateTime(2022, 12, 20));

            var q30 = productos.Where(p => p.ID % 2 == 0);

            var q31 = productos.Where(p => p.ID % 2 != 0);

            var q32 = productos.Where(p => p.Precio % 1 > 0.50m);

            var q33 = productos.Where(p => p.Nombre.Length > 10);


            // ==================== Logicos ===========================

            var q34 = productos.Where(p => EsPrimo(p.Stock));

            var q35 = productos.Where(p => p.Nombre.Contains("Pro"));

            var q36 = productos.Where(p => p.Stock % 5 == 0);

            var q37 = productos.Where(p => p.Descripcion.Length > 20);

            var q38 = productos.Where(p => p.Precio % 1 == 0);

            var q39 = productos.Where(p => p.Nombre.Split(' ').Length == 2);

            var q40 = productos.Count(p => p.Categoria != "General");


            // ==================== Imprimir resultados ===========================
            
            Console.WriteLine("\nEjercicio 3 - Productos con precio > 500:");
            foreach (var p in q3.Take(3))
            {
                Console.WriteLine($"\n==> {p.Nombre} - {p.Precio}\n");   
            }

            Console.WriteLine("\nEjercicio 8 - Productos ordenados por precio:");
            foreach (var p in q8.Take(3))
            {
                Console.WriteLine($"\n==> {p.Nombre} - {p.Precio}\n");
            }

            Console.WriteLine("\nEjercicio 14 - Total de productos:");
            Console.WriteLine($"\n==> {q14}\n");

            Console.WriteLine("\nEjercicio 17 - Producto mas caro:");
            Console.WriteLine($"\n==> {q17.Nombre} - {q17.Precio}\n");

            Console.WriteLine("\nEjercicio 23 - Categoria con mas productos:");
            Console.WriteLine($"\n==> {q23}\n");
        }

        static bool EsPrimo(int num)
        {
            if (num < 2) return false;
            for (int i = 2; i <= Math.Sqrt(num); i++)
                if (num % i == 0)
                    return false;

            return true;
        }
    }
}
