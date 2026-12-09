using System;

class typeCasting
{
    public static void Main()
    {
        double salary = 4564.595; // explicit or manual
        int salary1 = (int)salary; 

        Console.WriteLine(salary1);

        Console.WriteLine(Convert.ToDouble(salary1));

        string input = "10";

        bool isPass = int.TryParse(input, out int result);
        Console.WriteLine(result);
    }
}