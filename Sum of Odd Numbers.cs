using System;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sum of odd digits
            Console.Write("Enter numbers: ");
            int oddNumbers = Convert.ToInt32(Console.ReadLine());

            int totalOddSum = 0;
            String numberString = oddNumbers.ToString();

            for (int a = 0; a < numberString.Length; a++)
            {
                int digit = int.Parse(numberString[a].ToString());

                if (digit % 2 != 0)
                {
                    totalOddSum += digit;
                }
            }
            Console.WriteLine($"The total amout of the odd number is {totalOddSum}");
          
        }
    }
}
