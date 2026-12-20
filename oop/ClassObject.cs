
using System;

namespace OOP
{
    class Persone
    {
        public string name;
        public int age;
        public string mobile;
        public string email;

        public  void Display()
        {
            Console.WriteLine($"{name}");
            Console.WriteLine($"{age}");
            Console.WriteLine($"{mobile}");
            Console.WriteLine($"{email}");
        }
    }

    class Test
    {
        public static void Main()
        {
            Persone p1 = new Persone();

            p1.name = "Zakari Islam Jibon";
            p1.age = 21;
            p1.mobile = "01465455";
            p1.email = "zaka@gmail.com";

            Persone p2 = new Persone();

            p2.name = "Jahid";
            p2.age = 24;
            p2.mobile = "55466894";
            p2.email = "jahid@gmail.com";

            p2.Display();

            Console.WriteLine($"Name : {p1.name}");
            Console.WriteLine($"Age : {p1.age}");
            Console.WriteLine($"Mobile : {p1.mobile}");
            Console.WriteLine($"Email : {p1.email}");
        }
    }
}
