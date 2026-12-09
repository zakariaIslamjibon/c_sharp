
using System;

class StudentInfo
{
    public static void Main()
    {
        string fullName;
        int studentId;
        char group;
        long mobileNumber;

        Console.Write("Enter your full name: ");
        fullName = Console.ReadLine();

        Console.Write("Enter your ID: ");
        studentId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your group: ");
        group = Convert.ToChar(Console.ReadLine());

        Console.Write("Enter your mobile number: ");
        mobileNumber = Convert.ToInt64(Console.ReadLine());

        Console.WriteLine("\nStudent Information");
        Console.WriteLine("Name: " + fullName);
        Console.WriteLine("ID: " + studentId);
        Console.WriteLine("Group: " + group);
        Console.WriteLine("Mobile Number: " + mobileNumber);
    }
}
