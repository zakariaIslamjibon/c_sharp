using System;

class AreaofTriangle
{
    public static void Main()
    {
        // user input

        double basee, height;

        Console.Write("Enter Base : ");
        basee = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Height : ");
        height = Convert.ToDouble(Console.ReadLine());

        double triangle = 0.5 * basee * height;

        Console.WriteLine($"Area of Triangle = {basee} * {height} = {triangle}");
    }
}