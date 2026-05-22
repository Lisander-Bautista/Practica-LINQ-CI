using Practica_4.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Practica_4.Data
{
    internal class DataGenerador
    {
        static Random rand = new Random();

        static string[] categorias = {
            "Electronica", "Audio", "Almacenamiento", "General"
        };

        public static List<Producto> GenerarProductos(int cantidad) 
        {
            var lista = new List<Producto>();

            for (int i = 1; i <= cantidad; i++)
            {
                lista.Add(new Producto
                {
                    ID = i,
                    Nombre = "Producto " + i,
                    Descripcion = "Descripcion del producto " + i,
                    Precio = Math.Round((decimal)(rand.NextDouble() * 1000), 2),
                    Stock = rand.Next(1, 100),
                    Categoria = categorias[rand.Next(categorias.Length)],
                    FechaCreacion = DateTime.Now.AddDays(-rand.Next(1000))
                });
            }

            return lista;
        }
    }
}
