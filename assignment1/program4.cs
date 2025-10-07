using System;

namespace assignment1
{
    public class program4
    {
        public static void Run(string[] args)
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= n; i++)
                sum += i;

            Console.WriteLine("Sum of numbers from 1 to " + n + " is: " + sum);
            Console.ReadKey();
        }
    }
}


