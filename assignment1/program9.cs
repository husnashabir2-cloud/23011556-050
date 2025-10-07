using System;

namespace assignment1
{
    public class program9
    {
        public static void Run(string[] args)
        {
            int[] arr = new int[10];
            int evenCount = 0, oddCount = 0;

            Console.WriteLine("Enter 10 numbers:");
            for (int i = 0; i < 10; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
                if (arr[i] % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            Console.WriteLine("Even numbers: " + evenCount);
            Console.WriteLine("Odd numbers: " + oddCount);
            Console.ReadKey();
        }
    }
}

