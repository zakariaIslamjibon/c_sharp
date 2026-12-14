
using System;

class ifElse
{
    public static void Main()
    {
        double number;

        Console.Write("Enter Number : ");
        number = Convert.ToDouble(Console.ReadLine());

        if (number == 0)
        {
            Console.WriteLine($"Its ZERO : {number}");
        }

        else if (number > 0)
        {
            Console.WriteLine($"Its Positive : {number}");
        }
        else if(number < 0 )
        {
            Console.WriteLine($"its Neative : {number}");
        }

    }
}
