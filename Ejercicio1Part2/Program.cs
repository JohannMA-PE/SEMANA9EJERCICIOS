using System;

class Program
{

    static void Sumar( ref int valor)
    {
        valor = valor + 5;
    }

    static void Main()
    {
        int x = 10;
        Sumar(ref x);
        Console.WriteLine(x); //imprime 15
    }
}