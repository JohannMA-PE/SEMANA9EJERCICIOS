using System;

class Program
{

    static void Sumar( int valor)
    {
        valor = valor + 5;
    }

    static void Main()
    {
        int x = 10;
        Sumar(x);
        Console.WriteLine(x); //imprime 10
    }
}