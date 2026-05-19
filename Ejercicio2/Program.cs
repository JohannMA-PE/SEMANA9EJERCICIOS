using System;

class Program
{

    static void Sumar( ref int valor)
    {
        valor = valor + 5;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese un numero");
        int a = int.Parse(Console.ReadLine());
        int x = a;
        Sumar(ref x);
        Console.WriteLine(x); //imprime 15
    }
}