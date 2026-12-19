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

        object userOuterInput;
        object userInerInput;

        Console.Write($"Enter anything :");
        userOuterInput = Console.ReadLine();

        Console.Write("Entr your thing :");
        userInerInput = Console.ReadLine();


        for(int i = 1; i <= outerLoop; i++)
        {

            Console.WriteLine($"{i}. {userOuterInput}");

            for(int j = 1; j<= inerLoop ; j++)
            {
               Console.WriteLine($"{j}. {userInerInput}");
            }
            
        }
    }
}
