
using System;

namespace OOP
{
    class Persone
    {
        public string name;
        public int age;
        public string mobile;
        public string email;

        public void Same(string name, int age, string mobile, string email)
        {
            this.name = name;
            this.age = age;
            this.mobile = mobile;
            this.email = email;
        }

        public void Display()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Mobile: {mobile}");
            Console.WriteLine($"Email: {email}");
        }
    }

    class Test
    {
        public static void Main()
        {
            Persone p1 = new Persone();

            p1.name = "Zakaria Islam Jibon";
            p1.age = 21;
            p1.mobile = "01465455";
            p1.email = "zaka@gmail.com";

            Persone p2 = new Persone();

            p2.name = "Jahid";
            p2.age = 24;
            p2.mobile = "55466894";
            p2.email = "jahid@gmail.com";

            Persone p3 = new Persone();

            p3.Same("My Name", 21, "0164666", "myem@gmail.com");

            p1.Display();
            Console.WriteLine();

            p2.Display();
            Console.WriteLine();

            p3.Display();
        }
    }
}
