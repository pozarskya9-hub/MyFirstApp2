using System;
using System.Text;

namespace StringsHomeWork
{
    internal class Program
    {
        // ---------------- ЗАДАНИЕ 1 ----------------
        public static string ConcatenateStrings(string first, string second)
        {
            return first + second;
        }

        // ---------------- ЗАДАНИЕ 2 ----------------
        public static string GreetUser(string name, int age)
        {
            return $"Hello, {name}!\nYou are {age} years old.";
        }

        // ---------------- ЗАДАНИЕ 3 ----------------
        public static string GetStringInfo(string input)
        {
            int length = input.Length;
            string upper = input.ToUpper();
            string lower = input.ToLower();

            return $"Length: {length}\nUpper: {upper}\nLower: {lower}";
        }

        // ---------------- ЗАДАНИЕ 4 ----------------
        public static string GetFirstFiveCharacters(string input)
        {
            if (input.Length < 5)
                return input;

            return input.Substring(0, 5);
        }

        // ---------------- ЗАДАНИЕ 5 ----------------
        public static StringBuilder BuildSentenceFromArray(string[] words)
        {
            StringBuilder sb = new StringBuilder();

            foreach (string word in words)
            {
                sb.Append(word);
                sb.Append(' ');
            }

            return sb;
        }

        // ---------------- ЗАДАНИЕ 6 ----------------
        public static string ReplaceWords(string inputString, string wordToReplace, string replacementWord)
        {
            return inputString.Replace(wordToReplace, replacementWord);
        }

        // ---------------- MAIN ----------------
        static void Main(string[] args)
        {
            // Примеры проверки работы методов

            Console.WriteLine("=== Task 1 ===");
            Console.WriteLine(ConcatenateStrings("Hello", "World"));

            Console.WriteLine("\n=== Task 2 ===");
            Console.WriteLine(GreetUser("Alex", 22));

            Console.WriteLine("\n=== Task 3 ===");
            Console.WriteLine(GetStringInfo("Example"));

            Console.WriteLine("\n=== Task 4 ===");
            Console.WriteLine(GetFirstFiveCharacters("Programming"));

            Console.WriteLine("\n=== Task 5 ===");
            string[] words = { "This", "is", "a", "sentence" };
            Console.WriteLine(BuildSentenceFromArray(words).ToString());

            Console.WriteLine("\n=== Task 6 ===");
            string result = ReplaceWords("Hello world", "world", "universe");
            Console.WriteLine(result);
        }
    }
}
