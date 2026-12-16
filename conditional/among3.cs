
using System;

class Among3
{
    public static void Main()
    {
        int number1, number2, number3;

        Console.Write("Enter number 1 : ");
        number1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter number 2 : ");
        number2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter number 3 : ");
        number3 = Convert.ToInt32(Console.ReadLine());

        if (number1 > number2 && number1 > number3)
        {
            Console.WriteLine($"Number 1 is Larger : {number1}");
        }

        else if (number2 > number1 && number2 > number3)
        {
            Console.WriteLine($"Number 2 is Larger : {number2}");
        }

        else if (number3 > number1 && number3 > number2)
        {
            Console.WriteLine($"Number 3 is Larger : {number3}");
        }

        else if (number1 == number2 && number2 == number3)
        {
            Console.WriteLine("All Numbers are Equal");
        }

        else
        {
            Console.WriteLine("Two or more Numbers are Equal");
        }
    }
}
