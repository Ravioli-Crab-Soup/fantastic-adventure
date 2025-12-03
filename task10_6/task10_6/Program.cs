using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите n и k (k <= 9*n): ");
        string[] input = Console.ReadLine().Split();
        int n = int.Parse(input[0]);
        int k = int.Parse(input[1]);

        int minNum = (int)Math.Pow(10, n - 1);
        int maxNum = (int)Math.Pow(10, n) - 1;

        for (int num = minNum; num <= maxNum; num++)
        {
            int sumDigits = 0;
            int temp = num;
            while (temp > 0)
            {
                sumDigits += temp % 10;
                temp /= 10;
            }
            if (sumDigits == k)
            {
                Console.WriteLine(num);
            }
        }
    }
}
