using System;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите текст:");
        string input = Console.ReadLine();

        // Формируем массив слов без знаков препинания
        string[] words = Regex.Split(input, @"\W+").Where(w => !string.IsNullOrEmpty(w)).ToArray();

        Console.WriteLine("Исходный массив слов:");
        PrintWords(words);

        // Меняем регистр первой буквы на верхний
        CapitalizeFirstLetter(words);
        Console.WriteLine("\nПосле изменения регистра:");
        PrintWords(words);

        // Среднее арифметическое длины слов
        double avgLength = AverageWordLength(words);
        Console.WriteLine($"\nСредняя длина слов: {avgLength:F2}");

        // Массив с перевернутыми словами
        string[] reversedWords = ReverseWords(words);
        Console.WriteLine("\nПеревернутые слова:");
        PrintWords(reversedWords);
    }

    // Вывод элементов массива (каждый в новой строке)
    static void PrintWords(string[] words)
    {
        foreach (string word in words)
        {
            Console.WriteLine(word);
        }
    }

    // Изменяет регистр первой буквы каждого слова на верхний (in-place)
    static void CapitalizeFirstLetter(string[] words)
    {
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
            {
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
            }
        }
    }

    // Среднее арифметическое длины слов
    static double AverageWordLength(string[] words)
    {
        if (words.Length == 0) return 0;
        double sum = 0;
        foreach (string word in words)
        {
            sum += word.Length;
        }
        return sum / words.Length;
    }

    // Возвращает новый массив с перевернутыми словами (не меняет исходный)
    static string[] ReverseWords(string[] words)
    {
        string[] result = new string[words.Length];
        for (int i = 0; i < words.Length; i++)
        {
            char[] chars = words[i].ToCharArray();
            Array.Reverse(chars);
            result[i] = new string(chars);
        }
        return result;
    }
}
