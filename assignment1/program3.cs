using System;

namespace assignment1
{
    public class program3
    {
        public static void Run(string[] args)
        {
            Console.Write("Enter first number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter third number: ");
            int c = Convert.ToInt32(Console.ReadLine());

            int largest = a;
            if (b > largest) largest = b;
            if (c > largest) largest = c;

            Console.WriteLine("The largest number is: " + largest);
            Console.ReadKey();
        }
    }
}

