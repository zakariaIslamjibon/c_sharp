
using System;

class Shorthand
{
    public static void Main()
    {
        int number;

        Console.Write("Enter Number 0 to 9 : ");
        number = Convert.ToInt32(Console.ReadLine());

        string sms = number switch
        {
            0 => "Zero",
            1 => "One",
            2 => "Two",
            3 => "Three",
            4 => "Four",
            5 => "Five",
            6 => "Six",
            7 => "Seven",
            8 => "Eight",
            9 => "Nine",
            _ => "Default",
        };

        Console.WriteLine($"{sms} = {number}");
    }
}
