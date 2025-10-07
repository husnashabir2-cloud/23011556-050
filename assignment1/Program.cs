using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Assignment 1 Main Menu ===");
                Console.WriteLine("1. Even or Odd Checker");
                Console.WriteLine("2. Simple Calculator");
                Console.WriteLine("3. Grade Evaluator");
                Console.WriteLine("4. Sum of Natural Numbers");
                Console.WriteLine("5. Multiplication Table");
                Console.WriteLine("6. Factorial Calculator");
                Console.WriteLine("7. Reverse a Number");
                Console.WriteLine("8. Array – Find Maximum and Minimum");
                Console.WriteLine("9. Array – Count Even and Odd Numbers");
                Console.WriteLine("10. Array – Search Element");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter the program number you want to run (0–10): ");

                int choice;
                bool valid = int.TryParse(Console.ReadLine(), out choice);

                if (!valid)
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    Console.ReadKey();
                    continue;
                }

                if (choice == 0)
                    break;

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        program1.Run(args);
                        break;
                    case 2:
                        program2.Run(args);
                        break;
                    case 3:
                        program3.Run(args);
                        break;
                    case 4:
                        program4.Run(args);
                        break;
                    case 5:
                        program5.Run(args);
                        break;
                    case 6:
                        program6.Run(args);
                        break;
                    case 7:
                        program7.Run(args);
                        break;
                    case 8:
                        program8.Run(args);
                        break;
                    case 9:
                        program9.Run(args);
                        break;
                    case 10:
                        program10.Run(args);
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please select between 0 and 10.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey();
            }

            Console.WriteLine("\nThank you! Program ended.");
        }
    }
}
