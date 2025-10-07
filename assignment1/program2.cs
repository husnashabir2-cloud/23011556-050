using System;

namespace assignment1
{
    public class program2
    {
        public static void Run(string[] args)
        {
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /): ");
            char op = Convert.ToChar(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;
            if (op == '+')
                result = num1 + num2;
            else if (op == '-')
                result = num1 - num2;
            else if (op == '*')
                result = num1 * num2;
            else if (op == '/')
                result = num1 / num2;
            else
                Console.WriteLine("Invalid Operator");

            Console.WriteLine("Result: " + result);
            Console.ReadKey();
        }
    }
}


