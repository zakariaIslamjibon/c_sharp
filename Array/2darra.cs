using System;

class TwoDarra
{
    public static void Main()
    {
        int [,] matrix = {{1,2,3},{4,5,6}};

        foreach(int matrix1 in matrix)
        {
            Console.Write(matrix1);
        }
        Console.WriteLine(matrix[1,1]);

    }
}