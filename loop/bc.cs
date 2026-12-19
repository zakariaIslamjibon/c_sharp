
using System;

class Breakcontinue
{
    public static void Main()
    {
        for (int i = 1; i <= 100; i++)
        {
            if (i == 50)
            {
                for (int j = 50; j <= 60; j++)
                {
                    break;
                }
                
                i = 60;
                continue;
            }

            if (i >= 70 && i <= 80)
            {
                continue;
            }

            Console.WriteLine(i);
        }
    }
}
