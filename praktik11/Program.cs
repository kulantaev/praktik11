using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\n1. Факториал:");
        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"{i}! = {Factorial(i)}");
        }

        Console.WriteLine("\n2. Ряд Фибоначчи:");
        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"F({i}) = {Fibonacci(i)}");
        }

        Console.WriteLine("\n3. Максимальное значение в массиве:");
        int[] numbers = { 3, 7, 2, 9, 1, 8, 5 };
        Console.WriteLine($"Массив: [{string.Join(", ", numbers)}]");
        Console.WriteLine($"Максимальное значение: {FindMax(numbers)}");

        int[] numbers2 = { -5, -2, -10, -1 };
        Console.WriteLine($"Массив: [{string.Join(", ", numbers2)}]");
        Console.WriteLine($"Максимальное значение: {FindMax(numbers2)}");
    }

    static long Factorial(int n)
    {
        if (n <= 1)
            return 1;
        return n * Factorial(n - 1);
    }

    static long Fibonacci(int n)
    {

        if (n == 0)
            return 0;
        if (n == 1)
            return 1;

        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    static int FindMax(int[] array)
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("Массив не может быть пустым");

        return FindMaxRecursive(array, 0, array.Length - 1);
    }

    static int FindMaxRecursive(int[] array, int start, int end)
    {
        if (start == end)
            return array[start];
        if (end - start == 1)
            return Math.Max(array[start], array[end]);
        int mid = (start + end) / 2;
        int maxLeft = FindMaxRecursive(array, start, mid);
        int maxRight = FindMaxRecursive(array, mid + 1, end);
        return Math.Max(maxLeft, maxRight);
    }
}