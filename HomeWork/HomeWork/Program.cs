using System;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------------- ЗАДАНИЕ 1 ----------------
            int[] fibonacci = { 0, 1, 1, 2, 3, 5, 8, 13 };

            // ---------------- ЗАДАНИЕ 2 ----------------
            string[] months =
            {
                "January", "February", "March", "April",
                "May", "June", "July", "August",
                "September", "October", "November", "December"
            };

            // ---------------- ЗАДАНИЕ 3 ----------------
            int[,] matrix =
            {
                { (int)Math.Pow(2,1), (int)Math.Pow(3,1), (int)Math.Pow(4,1) },
                { (int)Math.Pow(2,2), (int)Math.Pow(3,2), (int)Math.Pow(4,2) },
                { (int)Math.Pow(2,3), (int)Math.Pow(3,3), (int)Math.Pow(4,3) }
            };

            // ---------------- ЗАДАНИЕ 4 ----------------
            double[][] jaggedArray =
            {
                new double[] { 1, 2, 3, 4, 5 },
                new double[] { Math.E, Math.PI },
                new double[]
                {
                    Math.Log10(1),
                    Math.Log10(10),
                    Math.Log10(100),
                    Math.Log10(1000)
                }
            };

            // ---------------- ЗАДАНИЕ 5 ----------------
            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };

            // копируем первые 3 элемента array → array2
            Array.Copy(array, array2, 3);

            // ---------------- ЗАДАНИЕ 6 ----------------
            Array.Resize(ref array, array.Length * 2);

            // ---------------- ВЫВОД ----------------
            Console.WriteLine("Fibonacci: " + string.Join(", ", fibonacci));
            Console.WriteLine("Months: " + string.Join(", ", months));

            Console.WriteLine("Matrix:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                Console.WriteLine(
                    matrix[i, 0] + " " +
                    matrix[i, 1] + " " +
                    matrix[i, 2]
                );
            }

            Console.WriteLine("Jagged array:");
            foreach (var arr in jaggedArray)
            {
                Console.WriteLine(string.Join(", ", arr));
            }

            Console.WriteLine("Array2 after copy: " + string.Join(", ", array2));
            Console.WriteLine("Array after resize: " + string.Join(", ", array));
        }
    }
}
