using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter first number:");
        if (!int.TryParse(Console.ReadLine(), out int a))
        {
            Console.WriteLine("Error: invalid input!");
            return;
        }

        Console.WriteLine("Enter second number:");
        if (!int.TryParse(Console.ReadLine(), out int b))
        {
            Console.WriteLine("Error: invalid input!");
            return;
        }

        Console.WriteLine("Enter operator (& | ^):");
        string op = Console.ReadLine();

        int result;

        switch (op)
        {
            case "&":
                result = a & b;
                break;

            case "|":
                result = a | b;
                break;

            case "^":
                result = a ^ b;
                break;

            default:
                Console.WriteLine("Error: invalid operator!");
                return;
        }

        Console.WriteLine($"Decimal: {result}");
        Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
        Console.WriteLine($"Hex: {Convert.ToString(result, 16)}");
    }
}
