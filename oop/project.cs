// Student management (Without Loop - Using Function/Recursion)
using System;
using System.Collections.Generic;

class Student
{
    string? _name;
    DateTime dateOfBirth;
    string? _id;

    public string? Name { get { return _name; } set { _name = value; } }

    public DateTime DateOfBirth
    {
        get { return dateOfBirth; }
        set
        {
            if (value > DateTime.Now)
            {
                throw new ArgumentException("Not a valid Date of Birth");
            }
            dateOfBirth = value;
        }
    }

    public string? Id { get { return _id; } set { _id = value; } }

    public Student(string? name, DateTime dateOfBirth, string? id)
    {
        Name = name;
        DateOfBirth = dateOfBirth;
        Id = id;
    }

    public void Display()
    {
        Console.WriteLine($"Name: {Name} | ID: {Id} |DOB: {DateOfBirth.ToShortDateString()}");
    }


    public static void AddStudents(List<Student> students)
    {
        try
        {
            Console.Write("\nEnter Student Name: ");
            string? name = Console.ReadLine();

            Console.Write("Enter Student ID: ");
            string? id = Console.ReadLine();

            Console.Write("Enter Date of Birth (YYYY-MM-DD): ");
            DateTime dob = DateTime.Parse(Console.ReadLine()!);

            Student s = new Student(name, dob, id);
            students.Add(s);
            Console.WriteLine("Student added successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Date format thik hoy ni! (Example: 2002-05-15)");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }

        Console.Write("\nAdd more Student? (y/n): ");
        string? choice = Console.ReadLine();

       
        if (choice?.ToLower() == "y")
        {
            AddStudents(students);
        }
    }

    public static void Main()
    {
        List<Student> students = new List<Student>();
        Console.WriteLine("Welcome Student Management");

       
        AddStudents(students);

        Console.WriteLine("\n================ All Students ================");
        
        students.ForEach(s => s.Display());
    }
}
