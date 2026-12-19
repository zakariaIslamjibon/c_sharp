
using System;

class DoWhile
{
    public static void Main()
    {
        int userNumber;
        Console.Write("Enter how much will you shoe : ");
        userNumber = Convert.ToInt32(Console.ReadLine());

        object userInput;
        Console.Write("Enter Your Thing : ");
        userInput = Console.ReadLine();

        int i = 1;

        do
        {
            Console.WriteLine($"{i} .{userInput}");
            i++;
        } while(i <= userNumber);
    }
}
