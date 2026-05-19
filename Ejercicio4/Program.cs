using System;

class Raiz
{
    public static void Main()
    {
        double x;
        Console.WriteLine("Ingrese un Numero");
        x = Convert.ToDouble(Console.ReadLine());
        Calcular(ref x);
        Console.WriteLine(" el cubo del numero es "+ x);
    }    
    static double Calcular(ref double a)
    {
        a = Math.Sqrt(a);
        return a;
    }

}   