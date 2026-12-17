
using System;

class TypePattern
{
    public static void Main()
    {
        object userInput;

        Console.Write("Enter anything : ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int number))
            userInput = number;
        else if (double.TryParse(input, out double decimalNumber))
            userInput = decimalNumber;
        else if (input.Length == 1)
            userInput = input[0];
        else
            userInput = input;

        object result = userInput switch
        {
            int => "Integer",
            double => "Double",
            char => "Character",
            string => "String",
            _ => "Invalid Type"
        };

        Console.WriteLine($"{userInput} is {result}");
    }
}
