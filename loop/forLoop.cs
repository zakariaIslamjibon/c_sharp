using System;

class ForLoop
{
    public static void Main()
    {
        int number;
        Console.Write("Enter Print Number :");
        number = Convert.ToInt32(Console.ReadLine());

        object userWant;
        Console.Write("Enter what you print : ");
        userWant = Console.ReadLine();

        for(int i = 1 ; i<= number ; i++)
        {
            Console.WriteLine($"{userWant}");
        }


    }
}