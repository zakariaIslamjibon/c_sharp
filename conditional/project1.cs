
using System;

class Project1
{
    public static void Main()
    {
        Console.WriteLine("1. Fahrenheit To Celsius");
        Console.WriteLine("2. Celsius To Fahrenheit");

        Console.Write("Enter your choice : ");
        int choice = Convert.ToInt32(Console.ReadLine());

        double result = 0;

        switch (choice)
        {
            case 1:
                Console.Write("Enter Fahrenheit : ");
                double fahrenheit = Convert.ToDouble(Console.ReadLine());

                result = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"Celsius = {result:F2}");
                break;

            case 2:
                Console.Write("Enter Celsius : ");
                double celsius = Convert.ToDouble(Console.ReadLine());

                result = (celsius * 9 / 5) + 32;
                Console.WriteLine($"Fahrenheit = {result:F2}");
                break;

            default:
                Console.WriteLine("Invalid Choice!");
                break;
        }
    }
}
