using System;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- ЗАДАНИЕ 1 ----------
            int a = 0;
            int b = 1;

            Console.WriteLine("Fibonacci:");
            Console.WriteLine(a);
            Console.WriteLine(b);

            for (int i = 2; i < 10; i++)
            {
                int c = a + b;
                Console.WriteLine(c);
                a = b;
                b = c;
            }

            Console.WriteLine();

            // ---------- ЗАДАНИЕ 2 ----------
            Console.WriteLine("Even numbers 2–20:");
            for (int i = 2; i <= 20; i += 2)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine();

            // ---------- ЗАДАНИЕ 3 ----------
            Console.WriteLine("Multiplication table 1–5:");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Console.Write(i * j + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            // ---------- ЗАДАНИЕ 4 ----------
            string password = "qwerty";
            string? input;

            do
            {
                Console.Write("Enter password: ");
                input = Console.ReadLine();
            }
            while (input != password);

            Console.WriteLine("Access granted!");

        }
    }
}
