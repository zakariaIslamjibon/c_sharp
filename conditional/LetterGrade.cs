
using System;

class LetterGrade
{
    public static void Main()
    {
        double marks;

        Console.Write("Enter Marks : ");
        marks = Convert.ToInt32(Console.ReadLine());

        if (marks >= 0 && marks <= 100)
        {
            if (marks <= 100 && marks >= 90)
            {
                Console.WriteLine("A+");
            }

            else if (marks <= 89 && marks >= 80)
            {
                Console.WriteLine("A");
            }

            else if (marks <= 79 && marks >= 70)
            {
                Console.WriteLine("B");
            }

            else if (marks <= 69 && marks >= 60)
            {
                Console.WriteLine("C");
            }

            else if (marks <= 59 && marks >= 50)
            {
                Console.WriteLine("D");
            }

            else if (marks <= 49 && marks >= 40)
            {
                Console.WriteLine("E");
            }

            else if (marks <= 39 && marks >= 0)
            {
                Console.WriteLine("Fail");
            }
        }
        else
        {
            Console.WriteLine($"Invalid Marks : {marks}");
        }

       
    }
}
