using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите a (1 < a < 2): ");
        double a = double.Parse(Console.ReadLine());
        double sum = 0;
        int n = 0;
        while (sum <= 1)
        {
            n++;
            sum += 1.0 / Math.Pow(a, Math.Pow(2, n - 1));
        }
        Console.WriteLine($"Наименьшее n = {n}");
    }
}
