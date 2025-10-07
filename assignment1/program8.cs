using System;

namespace assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ASSIGNMENT 1 MENU ===");
                Console.WriteLine("1. Even or Odd Checker");
                Console.WriteLine("2. Simple Calculator");
                Console.WriteLine("3. Largest of Three Numbers");
                Console.WriteLine("4. Sum of Natural Numbers");
                Console.WriteLine("5. Multiplication Table");
                Console.WriteLine("6. Factorial Calculator");
                Console.WriteLine("7. Reverse a Number");
                Console.WriteLine("8. Array – Find Maximum and Minimum");
                Console.WriteLine("9. Array – Count Even and Odd Numbers");
                Console.WriteLine("10. Array – Search Element");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice (0–10): ");

                string input = Console.ReadLine();
                int choice;
                bool valid = int.TryParse(input, out choice);

                if (!valid)
                {
                    Console.WriteLine("Invalid input. Press any key to try again...");
                    Console.ReadKey();
                    continue;
                }

                if (choice == 0)
                {
                    Console.WriteLine("Exiting program... Goodbye!");
                    break;
                }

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
                        Console.WriteLine("Invalid choice! Please enter a number between 0 and 10.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to main menu...");
                Console.ReadKey();
            }
        }
    }
}
