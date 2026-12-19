
using System;

class Nestedloop
{
    public static void Main()
    {
        int outerLoop;
        int inerLoop;

        Console.Write("Enter outer loop : ");
        outerLoop = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Iner Line : ");
        inerLoop = Convert.ToInt32(Console.ReadLine());

        object userOuterInput = "";
        object userInerInput = "";

        for (int i = 1; i <= outerLoop; i++)
        {
            Console.Write($"Enter Outer Input {i} : ");
            userOuterInput = Console.ReadLine();

            Console.WriteLine($"{i}. Outer : {userOuterInput}");

            for (int j = 1; j <= inerLoop; j++)
            {
                Console.Write($"Enter Inner Input {j} : ");
                userInerInput = Console.ReadLine();

                Console.WriteLine($"{j}. Inner : {userInerInput}");
            }
        }
    }
}
