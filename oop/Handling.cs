using System;

class AdditionExample
{
    public static void Main()
    {
        Console.WriteLine("Enter 2 Numbers to add:");
        int number1;
        int number2;

        try
        {
            Console.Write("Number 1: ");
            number1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Number 2: ");
            number2 = Convert.ToInt32(Console.ReadLine());

            int add = number1 + number2;
            Console.WriteLine($"{number1} + {number2} = {add}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"{e.Message}");
        }
        finally
        {
            Console.WriteLine("Good Bye...");
        }
    }
}
