using System;

namespace assignment1
{
    public class program6
    {
        public static void Run(string[] args)
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int fact = 1;
            int i = 1;

            while (i <= n)
            {
                fact *= i;
                i++;
            }

            Console.WriteLine("Factorial of " + n + " is: " + fact);
            Console.ReadKey();
        }
    }
}
