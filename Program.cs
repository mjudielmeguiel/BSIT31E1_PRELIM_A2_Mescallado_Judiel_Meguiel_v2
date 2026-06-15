using System;

namespace BSIT31E1_PRELIM_A2_Mescallado_Judiel_Meguiel
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                Console.Write("Enter first number (or 'exit' to quit): ");
                string input1 = Console.ReadLine();

                // Kung exit, titigil na
                if (input1.ToLower() == "exit")
                {
                    break;
                }

                if (!double.TryParse(input1, out double num1))
                {
                    Console.WriteLine("Invalid number! Try again.\n");
                    continue;
                }

                Console.Write("Enter second number: ");
                string input2 = Console.ReadLine();

                if (!double.TryParse(input2, out double num2))
                {
                    Console.WriteLine("Invalid number! Try again.\n");
                    continue;
                }


                Console.Write("Enter operator (+, -, *, /): ");
                string op = Console.ReadLine();

                double result = 0;
                bool validOp = true;

                if (op == "+")
                {
                    result = num1 + num2;
                }
                else if (op == "-")
                {
                    result = num1 - num2;
                }
                else if (op == "*")
                {
                    result = num1 * num2;
                }
                else if (op == "/")
                {

                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Cannot divide by zero!\n");
                        continue;
                    }
                    result = num1 / num2;
                }
                else
                {
                    validOp = false;
                    Console.WriteLine("Invalid operator! Use only +, -, *, /\n");
                }

                if (validOp)
                {
                    Console.WriteLine($"Result: {result}\n");
                }
            }

            Console.WriteLine("Program ends");
        }
    }
}