using System;

class Math
{
    public static void Main()
    {
        int result = 20+30;
        Console.WriteLine(result);
        Console.WriteLine(30-20*2);

        int num1, num2;
        int sub, mult, sum;
        num1 = 30;
        num2 = 40;

        sum = num1 +num2;
        mult = num1*num2;
        double div = (double)num1/num2;
        sub = num1 -num2;

        Console.WriteLine($"find sum = {num1} + {num2} = {sum}");
        Console.WriteLine(mult);
        Console.WriteLine($"{num1} / {num2} = {div.ToString("F2") } ");
        Console.WriteLine(sub);
    }
}