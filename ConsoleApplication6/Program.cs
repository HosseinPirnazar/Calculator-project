using System;
using System.Collections.Generic;

namespace ConsoleCalculator
{
    // Interface
    public interface ICalculate
    {
        double Calculate(string expression);
    }

    // Implementation
    public class Calculator : ICalculate
    {
        public double Calculate(string expression)
        {
            return Evaluate(expression);
        }

        private double Evaluate(string expr)
        {
            var values = new List<double>();
            var ops = new List<char>();

            for (int i = 0; i < expr.Length; i++)
            {
                // Skip spaces
                if (expr[i] == ' ') continue;

                // Unary minus: at start or after '('
                if (expr[i] == '-' && (i == 0 || expr[i - 1] == '('))
                {
                    values.Add(0);
                    ops.Add('-');
                    continue;
                }

                // Number (including decimal)
                if (char.IsDigit(expr[i]) || expr[i] == '.')
                {
                    string numStr = "";
                    while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                    {
                        numStr += expr[i];
                        i++;
                    }
                    i--;
                    values.Add(double.Parse(numStr));
                    continue;
                }

                // Open parenthesis
                if (expr[i] == '(')
                {
                    ops.Add('(');
                    continue;
                }

                // Close parenthesis: evaluate until '('
                if (expr[i] == ')')
                {
                    while (ops.Count > 0 && ops[ops.Count - 1] != '(')
                        ApplyOperation(values, ops);
                    if (ops.Count > 0 && ops[ops.Count - 1] == '(')
                        ops.RemoveAt(ops.Count - 1);
                    continue;
                }

                // Percentage %
                if (expr[i] == '%')
                {
                    // % means: take the last number and divide by 100
                    if (values.Count > 0)
                    {
                        double lastValue = values[values.Count - 1];
                        values[values.Count - 1] = lastValue / 100.0;
                    }
                    continue;
                }

                // Operators: + - * /
                if (expr[i] == '+' || expr[i] == '-' || expr[i] == '*' || expr[i] == '/')
                {
                    while (ops.Count > 0 && Precedence(ops[ops.Count - 1]) >= Precedence(expr[i]))
                        ApplyOperation(values, ops);
                    ops.Add(expr[i]);
                }
            }

            // Apply remaining operators
            while (ops.Count > 0)
                ApplyOperation(values, ops);

            if (values.Count != 1)
                throw new Exception("Invalid expression");
            return values[0];
        }

        private int Precedence(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/' || op == '%') return 2;
            return 0;
        }

        private void ApplyOperation(List<double> values, List<char> ops)
        {
            if (values.Count < 2 || ops.Count == 0)
                throw new Exception("Invalid expression");

            double b = values[values.Count - 1]; values.RemoveAt(values.Count - 1);
            double a = values[values.Count - 1]; values.RemoveAt(values.Count - 1);
            char op = ops[ops.Count - 1]; ops.RemoveAt(ops.Count - 1);

            double result = 0;
            switch (op)
            {
                case '+': result = a + b; break;
                case '-': result = a - b; break;
                case '*': result = a * b; break;
                case '/':
                    if (b == 0) throw new DivideByZeroException("Division by zero");
                    result = a / b;
                    break;
                default:
                    throw new Exception("Unknown operator" + op);
            }
            values.Add(result);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Advanced Calculator";
            ICalculate calc = new Calculator();

            Console.WriteLine("==============================================");
            Console.WriteLine("          ADVANCED CALCULATOR");
            Console.WriteLine("==============================================");
            Console.WriteLine("Rules:");
            Console.WriteLine("  * Supports + - * / % ( ) operators");
            Console.WriteLine("  * Respects operator precedence (* / % before + -)");
            Console.WriteLine("  * Supports parentheses and nested parentheses");
            Console.WriteLine("  * Supports negative numbers and decimals");
            Console.WriteLine("  * % converts number to percentage (divide by 100)");
            Console.WriteLine("Type 'exit' to quit, 'help' for examples.\n");

            while (true)
            {
                Console.Write("Expression: ");
                string input = Console.ReadLine().Trim();

                if (string.IsNullOrEmpty(input))
                    continue;

                if (input.ToLower() == "exit")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                if (input.ToLower() == "help")
                {
                    Console.WriteLine("\nExamples:");
                    Console.WriteLine("  2+3*4       = 14");
                    Console.WriteLine("  (2+3)*4     = 20");
                    Console.WriteLine("  50%         = 0.5");
                    Console.WriteLine("  200+10%     = 200.1");
                    Console.WriteLine("  200*50%     = 100");
                    Console.WriteLine("  -5+3        = -2");
                    Console.WriteLine();
                    continue;
                }

                try
                {
                    double result = calc.Calculate(input);
                    
                    // Show user's expression and result
                    Console.WriteLine("You entered:"+  input);
                    Console.WriteLine("Result: " + result);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("You entered: " + input);
                    Console.WriteLine("Error: " +ex.Message);
                }
                catch (Exception)
                {
                    Console.WriteLine("You entered: " +input);
                    Console.WriteLine("Error: Invalid expression\n");
                }
            }
        }
    }
}