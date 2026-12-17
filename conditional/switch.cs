
using System;

class Switch
{
    public static void Main()
    {
        int number;

        Console.Write("Enter Number 0 to 9 : ");
        number = Convert.ToInt32(Console.ReadLine());

        switch (number)
        {
            case 0:
                Console.WriteLine($"Zero : {number}");
                break;

            case 1:
                Console.WriteLine($"One : {number}");
                break;

            case 2:
                Console.WriteLine($"Two : {number}");
                break;

            case 3:
                Console.WriteLine($"Three : {number}");
                break;

            case 4:
                Console.WriteLine($"Four : {number}");
                break;

            case 5:
                Console.WriteLine($"Five : {number}");
                break;

            case 6:
                Console.WriteLine($"Six : {number}");
                break;

            case 7:
                Console.WriteLine($"Seven : {number}");
                break;

            case 8:
                Console.WriteLine($"Eight : {number}");
                break;

            case 9:
                Console.WriteLine($"Nine : {number}");
                break;

            default:
                Console.WriteLine("Invalid Number!");
                break;
        }
    }
}
