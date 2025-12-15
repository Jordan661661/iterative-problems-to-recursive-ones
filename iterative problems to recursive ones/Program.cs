using System;

class Program
{
    static void Main(string[] args)
    {
        // Problem 1: Factorial
        Console.WriteLine("Problem 1: Factorial");
        Console.WriteLine("Iterative: " + FactorialIterative(5));
        Console.WriteLine("Recursive: " + FactorialRecursive(5));

        // Problem 2: Sum of first N numbers
        Console.WriteLine("\nProblem 2: Sum of first N numbers");
        Console.WriteLine("Iterative: " + SumIterative(5));
        Console.WriteLine("Recursive: " + SumRecursive(5));

        // Problem 3: Countdown
        Console.WriteLine("\nProblem 3: Countdown");
        Console.WriteLine("Iterative:");
        CountdownIterative(5);
        Console.WriteLine("Recursive:");
        CountdownRecursive(5);
    }

    //Problem 1: Factorial
    static int FactorialIterative(int n)
    {
        int result = 1;
        for (int i = 1; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }

    static int FactorialRecursive(int n)
    {
        if (n == 0 || n == 1)
            return 1;
        return n * FactorialRecursive(n - 1);
    }

    //Problem 2: Sum of first N numbers
    static int SumIterative(int n)
    {
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }
        return sum;
    }

    static int SumRecursive(int n)
    {
        if (n == 0)
            return 0;
        return n + SumRecursive(n - 1);
    }

    //Problem 3: Countdown
    static void CountdownIterative(int n)
    {
        while (n > 0)
        {
            Console.WriteLine(n);
            n--;
        }
    }

    static void CountdownRecursive(int n)
    {
        if (n == 0)
            return;
        Console.WriteLine(n);
        CountdownRecursive(n - 1);
    }
}