using Practica_4.Data;
using Practica_4.Modelos;
using Practica_4.Services;
using System;
using System.Collections.Generic;

class Program
{
    static void Main() 
    {
        List<Producto> productos = DataGenerador.GenerarProductos(50);

        LINQQueries.Ejecutar(productos);

        Console.WriteLine("\n======================> Consultas ejecutadas correctamente. <======================");

    }
}
