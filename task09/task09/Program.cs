using System;

class Program
{
    static double Fx(double x)
    {
        if (Math.Sin(x) > 0)
            return Math.Sin(x);
        else if (Math.Sin(x) == 0)
            return 0;
        else
            return -Math.Sin(x);
    }

    static void Main()
    {
        Console.Write("Введите x: ");
        double x = double.Parse(Console.ReadLine());
        double result = Fx(x);
        Console.WriteLine($"f({x}) = {result}");
    }
}

