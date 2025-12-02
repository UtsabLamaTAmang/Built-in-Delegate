using System;

class Program
{
    // Method that processes numbers based on a condition
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (var num in numbers)
        {
            if (condition(num))
            {
                Console.Write(num + " ");
            }
        }
        Console.WriteLine();
    }

    static void Main()
    {
        int[] numbers = { 5, 12, 7, 20, 3, 18, 9 };

        // Print only even numbers
        Console.Write("Even numbers: ");
        ProcessNumbers(numbers, n => n % 2 == 0); // Lambda expression for even numbers

        // Print only numbers greater than 10
        Console.Write("Numbers greater than 10: ");
        ProcessNumbers(numbers, n => n > 10); // Lambda expression for numbers > 10
    }
}