using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите натуральное число n: ");
        int n = int.Parse(Console.ReadLine());
        long sum = 0;
        for (int i = 1; i <= n; i++)
        {
            long power = 1;
            for (int j = 1; j <= i; j++)
            {
                power *= i;
            }
            sum += power;
        }
        Console.WriteLine($"Сумма = {sum}");
    }
}
