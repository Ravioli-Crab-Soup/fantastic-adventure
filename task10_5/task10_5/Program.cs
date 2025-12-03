using System;

class Program
{
    static double F(double x, double a, double b, double c, double d)
    {
        return Math.Pow(x, 4) - a * Math.Pow(x, 3) - b * Math.Pow(x, 2) - c * x - d;
    }

    static void Main()
    {
        Console.Write("Введите a, b, c, d и ε: ");
        string[] input = Console.ReadLine().Split();
        double a = double.Parse(input[0]), b = double.Parse(input[1]);
        double c = double.Parse(input[2]), d = double.Parse(input[3]);
        double epsilon = double.Parse(input[4]);

        int n = 1;
        while (F(n, a, b, c, d) <= 0) n++;

        double left = 0, right = n;
        while (right - left > epsilon)
        {
            double mid = (left + right) / 2;
            if (F(mid, a, b, c, d) > 0)
            {
                right = mid;
            }
            else
            {
                left = mid;
            }
        }
        Console.WriteLine($"Корень: {left:F6}");
    }
}
