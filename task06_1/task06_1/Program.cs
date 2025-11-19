using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите текст на английском:");
        string input = Console.ReadLine().ToUpper();   // Leet обычно в верхнем регистре
        string leet = ToLeet(input);
        Console.WriteLine("Leet-версия:");
        Console.WriteLine(leet);
    }

    static string ToLeet(string text)
    {
        // Словарь замен (буква → Leet-символы)
        var leetDict = new Dictionary<char, string>
        {
            {'A', "4"},   {'B', "8"},   {'C', "("},   {'D', "|)"},
            {'E', "3"},   {'F', "|="},  {'G', "6"},   {'H', "|-|"},
            {'I', "!"},   {'J', ")"},   {'K', "|<"},  {'L', "1"},
            {'M', @"|\/|"}, {'N', @"|\|"}, {'O', "0"},  {'P', "|>"},
            {'Q', "9"},   {'R', "|2"},  {'S', "5"},   {'T', "7"},
            {'U', @"|_|"}, {'V', @"\/"}, {'W', @"\/\/"}, {'X', "><"},
            {'Y', "'/"},  {'Z', "2"}
        };

        StringBuilder sb = new StringBuilder();
        foreach (char c in text)
        {
            if (leetDict.TryGetValue(c, out string replacement))
                sb.Append(replacement);
            else
                sb.Append(c);           // символы, которых нет в таблице, оставляем как есть
        }
        return sb.ToString();
    }
}