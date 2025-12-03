using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите натуральное число n: ");
        long n = long.Parse(Console.ReadLine());
        Console.Write("Введите k (0 <= k <= 8): ");
        int k = int.Parse(Console.ReadLine());
        int sum = 0;
        long temp = n;
        while (temp > 0)
        {
            int digit = (int)(temp % 10);
            if (digit > k)
            {
                sum += digit;
            }
            temp /= 10;
        }
        Console.WriteLine($"Сумма цифр, больших {k}: {sum}");
    }
}
