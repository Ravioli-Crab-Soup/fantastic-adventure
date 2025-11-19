using System;

class Program
{
    static void Main()
    {
        string s = "апельсин";
        string pen = s.Substring(1, 1) + s.Substring(2, 1) + s.Substring(7, 1) + s.Substring(4, 1);
        string spaniel = s.Substring(5, 1) + s.Substring(1, 1) + s.Substring(0, 1)
                       + s.Substring(7, 1) + s.Substring(6, 1) + s.Substring(2, 1)
                       + s.Substring(3, 2); // 'л'+'ь'
        Console.WriteLine($"Исходное: {s}");
        Console.WriteLine($"Пень: {pen}");
        Console.WriteLine($"Спаниель: {spaniel}");
    }
}