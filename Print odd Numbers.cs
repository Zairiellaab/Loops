using System;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Print Odd Numbers
            for (int odd = 1; odd <= 50; odd++)
            {
                if (odd % 2 != 0)
                {
                    Console.WriteLine($"the odd numbers are: {odd}");
                }
            }   
        }
    }
}
