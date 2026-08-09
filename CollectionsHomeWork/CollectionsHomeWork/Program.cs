using System;
using System.Collections.Generic;

namespace CollectionsHomeWork
{
    internal class Program
    {
        // ------------------ ЗАДАНИЕ 1 ------------------
        private class ListTask
        {
            private readonly List<string> _list = new();

            public void TaskLoop()
            {
                Console.WriteLine("Task 1: List of strings. Type -exit to stop.");

                _list.Add("Apple");
                _list.Add("Banana");
                _list.Add("Orange");

                Console.WriteLine("Enter a new string:");
                string? input = Console.ReadLine();
                if (input is null || input == "-exit")
                    return;

                _list.Add(input);

                Console.WriteLine("Current list:");
                foreach (var item in _list)
                    Console.WriteLine(item);

                Console.WriteLine("Enter another string to insert in the middle:");
                string? middleInput = Console.ReadLine();
                if (middleInput is null || middleInput == "-exit")
                    return;

                int middleIndex = _list.Count / 2;
                _list.Insert(middleIndex, middleInput);

                Console.WriteLine("Updated list:");
                foreach (var item in _list)
                    Console.WriteLine(item);
            }
        }

        // ------------------ ЗАДАНИЕ 2 ------------------
        private class DictionaryTask
        {
            private readonly Dictionary<string, int> _students = new();

            public void TaskLoop()
            {
                Console.WriteLine("Task 2: Students dictionary. Type -exit to stop.");

                Console.WriteLine("Enter student name:");
                string? name = Console.ReadLine();
                if (name is null || name == "-exit")
                    return;

                Console.WriteLine("Enter student grade (2–5):");
                string? gradeInput = Console.ReadLine();
                if (gradeInput is null || gradeInput == "-exit")
                    return;

                if (!int.TryParse(gradeInput, out int grade) || grade < 2 || grade > 5)
                {
                    Console.WriteLine("Invalid grade. Must be between 2 and 5.");
                    return;
                }

                _students[name] = grade;

                Console.WriteLine("Enter student name to check grade:");
                string? checkName = Console.ReadLine();
                if (checkName is null || checkName == "-exit")
                    return;

                if (_students.TryGetValue(checkName, out int result))
                {
                    Console.WriteLine($"Grade of {checkName}: {result}");
                }
                else
                {
                    Console.WriteLine("Student not found.");
                }
            }
        }

        // ------------------ ЗАДАНИЕ 3 ------------------
        private class LinkedListTask
        {
            private class Node
            {
                public string Value { get; }
                public Node? Next { get; set; }
                public Node? Prev { get; set; }

                public Node(string value)
                {
                    Value = value;
                }
            }

            private Node? _head;
            private Node? _tail;

            public void TaskLoop()
            {
                Console.WriteLine("Task 3: Doubly linked list. Type -exit to stop.");
                Console.WriteLine("Enter 3 to 6 elements:");

                int count = 0;

                while (count < 6)
                {
                    string? input = Console.ReadLine();
                    if (input is null || input == "-exit")
                        return;

                    AddLast(input);
                    count++;

                    if (count >= 3)
                    {
                        Console.WriteLine("Enter more or type -exit to stop input.");
                    }
                }

                Console.WriteLine("Forward order:");
                PrintForward();

                Console.WriteLine("Backward order:");
                PrintBackward();
            }

            private void AddLast(string value)
            {
                Node newNode = new(value);

                if (_head is null)
                {
                    _head = newNode;
                    _tail = newNode;
                }
                else
                {
                    _tail!.Next = newNode;
                    newNode.Prev = _tail;
                    _tail = newNode;
                }
            }

            private void PrintForward()
            {
                Node? current = _head;
                while (current is not null)
                {
                    Console.WriteLine(current.Value);
                    current = current.Next;
                }
            }

            private void PrintBackward()
            {
                Node? current = _tail;
                while (current is not null)
                {
                    Console.WriteLine(current.Value);
                    current = current.Prev;
                }
            }
        }

        // ------------------ MAIN ------------------
        static void Main(string[] args)
        {
            Console.WriteLine("Enter 1, 2 or 3 to run task 1, 2 or 3:");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int task))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            switch (task)
            {
                case 1:
                    CheckTaskFirst();
                    break;

                case 2:
                    CheckTaskSecond();
                    break;

                case 3:
                    CheckTaskThird();
                    break;

                default:
                    Console.WriteLine("Task not found.");
                    break;
            }
        }

        private static void CheckTaskFirst()
        {
            var listTask = new ListTask();
            listTask.TaskLoop();
        }

        private static void CheckTaskSecond()
        {
            var dictTask = new DictionaryTask();
            dictTask.TaskLoop();
        }

        private static void CheckTaskThird()
        {
            var linkedTask = new LinkedListTask();
            linkedTask.TaskLoop();
        }
    }
}
