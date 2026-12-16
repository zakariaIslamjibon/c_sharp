
using System;

class LargeSmall
{
    public static void Main()
    {
        double number1, number2;

        Console.Write("Enter Number 1 : ");
        number1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Number 2 : ");
        number2 = Convert.ToDouble(Console.ReadLine());

        if (number1 > number2)
        {
            Console.WriteLine($"Number 1 is Larger : {number1}");
        }
        else if (number2 > number1)
        {
            Console.WriteLine($"Number 2 is Larger : {number2}");
        }
        else
        {
            Console.WriteLine("Both Numbers are Equal");
        }
    }
}
