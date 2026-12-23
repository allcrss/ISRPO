using System;

namespace ISRPO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Number checker (master version)");
            Console.Write("Enter an integer number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n > 0)
            {
                Console.WriteLine("The number is positive");
            }
            else if (n < 0)
            {
                Console.WriteLine("The number is negative");
            }
            else
            {
                Console.WriteLine("The number is zero");
            }
        }
    }
}