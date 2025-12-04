using System;

public static class NumbersProcessor
{
    /// <summary>
    /// Processes the given numbers and writes those that satisfy the provided condition to the console.
    /// </summary>
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        if (numbers is null) throw new ArgumentNullException(nameof(numbers));
        if (condition is null) throw new ArgumentNullException(nameof(condition));

        foreach (var n in numbers)
        {
            if (condition(n))
                Console.WriteLine(n);
        }
    }

    /// <summary>
    /// Demonstrates usage: prints even numbers and numbers greater than 10.
    /// Call NumbersProcessor.RunDemo() from Program.Main() to execute.
    /// </summary>
    public static void RunDemo()
    {
        int[] sample = { 1, 2, 3, 4, 10, 11, 12, 20, 7, 8 };

        Console.WriteLine("Even numbers:");
        ProcessNumbers(sample, n => n % 2 == 0);

        Console.WriteLine("\nNumbers greater than 10:");
        ProcessNumbers(sample, n => n > 10);
    }
}