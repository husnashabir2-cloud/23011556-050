using System;

namespace assignment1
{
    public class program7
    {
        public static void Run(string[] args)
        {
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            int reversed = 0;

            while (num != 0)
            {
                int digit = num % 10;
                reversed = reversed * 10 + digit;
                num /= 10;
            }

            Console.WriteLine("Reversed number: " + reversed);
            Console.ReadKey();
        }
    }
}

