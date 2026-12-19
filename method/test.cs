
using System;

class Test1
{
    public static void Add()
    {
        int result;
        int number1;
        int number2;

        Console.WriteLine("Addition");

        Console.Write("Enter Number 1 : ");
        number1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Number 2 : ");
        number2 = Convert.ToInt32(Console.ReadLine());

        result = number1 + number2;

        Console.WriteLine($"{number1} + {number2} = {result}");
    }

    public static void Sub(int number1, int number2)
    {
        int result;

        Console.WriteLine("Subtraction");

        result = number1 - number2;

        Console.WriteLine($"{number1} - {number2} = {result}");
    }

    public static void Main()
    {
        Add();
        Sub(10, 5);
    }
}
