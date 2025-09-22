using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numeros = new List<int>();
        int numero;

        Console.WriteLine("Ingrese números para calcular el promedio (ingrese -1 para terminar):");

        while (true)
        {
            numero = int.Parse(Console.ReadLine());
            if (numero == -1)
                break;
            numeros.Add(numero);
        }

        if (numeros.Count > 0)
        {
            double promedio = (double)numeros.Sum() / numeros.Count;
            Console.WriteLine($"El promedio es: {promedio}");
        }
        else
        {
            Console.WriteLine("No se ingresaron números.");
        }
    }
}

