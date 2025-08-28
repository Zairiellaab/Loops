using System;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // sum of square
            int sumSquares = 0;

            for (int square = 1; square <= 10; square++)
            {
                sumSquares += square * square;
            }

            Console.WriteLine($"The sum of squres are: {sumSquares}");
        }
    }
}
