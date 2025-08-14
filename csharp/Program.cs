using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public int Marks;
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();

        while (true)
        {
            Console.WriteLine("\n1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Exit");
            Console.Write("Choose option: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Student s = new Student();
                Console.Write("Enter name: ");
                s.Name = Console.ReadLine();
                Console.Write("Enter marks: ");
                s.Marks = int.Parse(Console.ReadLine());
                students.Add(s);
                Console.WriteLine("Student added!");
            }
            else if (choice == 2)
            {
                int total = 0;
                foreach (var s in students)
                {
                    Console.WriteLine($"{s.Name} - {s.Marks}");
                    total += s.Marks;
                }
                if (students.Count > 0)
                {
                    Console.WriteLine($"Average Marks: {total / students.Count}");
                }
            }
            else if (choice == 3)
            {
                break;
            }
        }
    }
}
