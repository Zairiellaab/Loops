using System;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Power of a number
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the power: ");
            int power = Convert.ToInt32(Console.ReadLine());

            double total = 1;

            for (int b = 0; b < power; b++)
            {
                total *= number;
            }

             Console.WriteLine($"{number}^{power} = {total}");
   
        }
    }
}
