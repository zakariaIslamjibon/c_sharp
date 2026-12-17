
using System;

class Week
{
    public static void Main()
    {
        string week;

        Console.Write("Enter Week Day : ");
        week = Console.ReadLine();

        switch (week.ToLower())
        {
            case "sunday":
            case "monday":
            case "tuesday":
            case "wednesday":
            case "thursday":
                Console.WriteLine($"Working day {week}");
                break;

            case "friday":
            case "saturday":
                Console.WriteLine($"Day of {week}");
                break;

            default:
                Console.WriteLine("Invalid Week Day!");
                break;
        }
    }
}
