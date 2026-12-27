using System;

class Array
{
    public static void Main()
    {
        string[] name = new string[3];
        name[0] = "Zakaria";
        name[1] = "Islam";
        name[2] = "Jibon";

       

        for(int i = 0 ; i<name.Length; i++)
        {
             Console.WriteLine(name[i]);
        }
    }
}