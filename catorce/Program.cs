// Cree un diccionario de ciudades y muestre solo las claves en una línea y luego solo los valores.

using System;
using System.Collections.Generic;
using System.Drawing;

class Program
{
    static void Main()
    {
        Dictionary<int, (string pais, string ciudad)> ciudades = new Dictionary<int, (string, string)>();
        
            ciudades.Add(1, ("España", "Madrid"));
            ciudades.Add(2, ("Francia", "París"));
            ciudades.Add(3, ("Italia", "Roma"));
            ciudades.Add(4, ("Alemania", "Berlín"));
        
        
        Console.WriteLine("Claves:");// Mostrar solo las claves
        foreach (var ciudad in ciudades.Keys)
        {
            Console.WriteLine(ciudad);
        }
        Console.WriteLine();
        
        Console.WriteLine("Valores (Países):");// Mostrar solo países
        foreach (var pais in ciudades.Values)
        {
            Console.WriteLine("País: " + pais.pais + ", Ciudad: " + pais.ciudad);
        }


    }
}
  