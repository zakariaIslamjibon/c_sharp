
using System;

class AreaofCircle
{
    public static void Main()
    {
        // user input

        double radius;

        Console.Write("Enter radius : ");
        radius = Convert.ToDouble(Console.ReadLine());

        double circle = 3.1416 * (radius * radius);

        Console.WriteLine($"Area of Circle = {circle}");
    }
}
