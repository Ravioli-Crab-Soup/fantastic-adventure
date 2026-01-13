using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите m (5-20): ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Введите n (5-20): ");
        int n = int.Parse(Console.ReadLine());

        int[,] array = new int[m, n];
        Random rand = new Random();

        // Заполнение массива
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                array[i, j] = rand.Next(0, 100);

        // Вывод массива
        PrintArray(array);

        // Задача а) Элемент, делящийся на заданное число
        Console.Write("Введите число для деления: ");
        int divisor = int.Parse(Console.ReadLine());
        FindDivisibleElement(array, divisor);

        // Задача б) Произведение четных элементов столбцов
        ColumnEvenProducts(array);
    }

    // Вывод массива с форматированием
    static void PrintArray(int[,] arr)
    {
        Console.WriteLine("\nМассив:");
        for (int i = 0; i < arr.GetLength(0); i++)
        {
            for (int j = 0; j < arr.GetLength(1); j++)
            {
                Console.Write($"{arr[i, j],3} ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    // а) Поиск элемента, делящегося на заданное число
    static void FindDivisibleElement(int[,] arr, int divisor)
    {
        bool found = false;
        for (int i = 0; i < arr.GetLength(0) && !found; i++)
        {
            for (int j = 0; j < arr.GetLength(1) && !found; j++)
            {
                if (arr[i, j] % divisor == 0)
                {
                    Console.WriteLine($"Найден элемент {arr[i, j]} в позиции [{i},{j}]");
                    found = true;
                }
            }
        }
        if (!found)
            Console.WriteLine("Нет элементов, делящихся на заданное число");
    }

    // б) Произведение четных элементов каждого столбца
    static void ColumnEvenProducts(int[,] arr)
    {
        int rows = arr.GetLength(0);
        int cols = arr.GetLength(1);

        Console.WriteLine("Произведения четных элементов столбцов:");
        for (int j = 0; j < cols; j++)
        {
            long product = 1;
            bool hasEven = false;

            for (int i = 0; i < rows; i++)
            {
                if (arr[i, j] % 2 == 0)
                {
                    product *= arr[i, j];
                    hasEven = true;
                }
            }

            if (hasEven)
                Console.WriteLine($"Столбец {j}: {product}");
            else
                Console.WriteLine($"Столбец {j}: нет четных элементов");
        }
    }
}
