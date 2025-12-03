using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество элементов n: ");
        int n = int.Parse(Console.ReadLine());
        double totalConductance = 0;
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите сопротивление R{i + 1} (Ом): ");
            double R = double.Parse(Console.ReadLine());
            totalConductance += 1.0 / R;
        }
        double totalResistance = 1.0 / totalConductance;
        Console.WriteLine($"Общее сопротивление цепи: {totalResistance:F3} Ом");
    }
}
