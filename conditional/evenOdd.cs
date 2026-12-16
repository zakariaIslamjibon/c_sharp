using System;

class EvenOdd
{
    public static void Main()
    {
        int number;
        Console.Write("Enter number : ");
        number = Convert.ToInt32(Console.ReadLine());

        if(number % 2 == 0)
        {
            Console.WriteLine($"Ist Even : {number}");
        }
        else
        {
            Console.WriteLine($"Its ODD : {number}");
        }
    }
}