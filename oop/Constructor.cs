
using System;

namespace OOP
{
    class Constructor
    {
        public string name;
        public int age;
        private string mobile;
        private string email;

        // Parameterized Constructor
        public Constructor(string name, int age, string mobile, string email)
        {
            this.name = name;
            this.age = age;
            this.mobile = mobile;
            this.email = email;
        }

        public void Same(string name, int age, string mobile, string email)
        {
            this.name = name;
            this.age = age;
            this.mobile = mobile;
            this.email = email;
        }

        public void SetMobile(string m)
        {
            mobile = m;
        }

        public string GetMobile()
        {
            return mobile;
        }

        //Properties

        public string Email
        {
           get { return email; }
           set { email = value; }
        }

        public void Display()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Mobile: {mobile}");
            Console.WriteLine($"Email: {email}");
        }
    }

    class Test1
    {
        public static void Main()
        {
            Constructor p1 = new Constructor( "Zakaria Islam Jibon", 21, "01465455", "zaka@gmail.com");

            Constructor p2 = new Constructor("Jahid", 24, "55466894", "jahid@gmail.com" );

            Constructor p3 = new Constructor("My Name", 21, "0164666", "myem@gmail.com");

            Constructor p4 = new Constructor("Constructor", 24, "4454456", "Constructor@gmail.com");

            p1.Display();
            Console.WriteLine();

            p2.Display();
            Console.WriteLine();

            p3.Display();
            Console.WriteLine();

            p4.SetMobile("01934554646");
            p4.Email = "myemai@gmail.com";
            p4.Display();

        }
    }
}
