using System;

namespace assignment1
{
    public class program1
    {
        public static void Run(string[] args)
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
                Console.WriteLine(number + " is Even.");
            else
                Console.WriteLine(number + " is Odd.");

            Console.ReadKey();
        }
    }
}



