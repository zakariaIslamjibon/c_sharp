
using System;

namespace OOP
{
    class Student
    {
        public string name;
        public int age;

        public readonly string mobile;
        public readonly string email = "student@gmail.com";

        // Constructor
        public Student(string mobile)
        {
            this.mobile = mobile;
        }

        public void Display()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Mobile: {mobile}");
            Console.WriteLine($"Email: {email}");
        }
    }

    class ReadOnly
    {
        public static void Main()
        {
            Student p1 = new Student("01712345678");

            p1.name = "Zakaria";
            p1.age = 21;

            p1.Display();
        }
    }
}
