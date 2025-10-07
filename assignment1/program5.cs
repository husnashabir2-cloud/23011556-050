using System;

namespace assignment1
{
    public class program5
    {
        public static void Run(string[] args)
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
                Console.WriteLine(n + " x " + i + " = " + (n * i));

            Console.ReadKey();
        }
    }
}

