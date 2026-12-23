using System;

namespace ISRPO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Number checker");
            Console.WriteLine();
            Console.WriteLine("Menu:");
            Console.WriteLine("1 - Check the sign of a number");
            Console.WriteLine("2 - Exit");
            Console.Write("Select menu item: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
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
                    break;
                case 2:
                    Console.WriteLine("Exit");
                    break;
                default:
                    Console.WriteLine("Invalid menu item entered");
                    break;
            }
        }
    }
}