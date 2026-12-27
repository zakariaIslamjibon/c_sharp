using System;

class Foreach
{
    public static void Main()
    {
        string[] name = new string[3];
        name[0] = "Zakaria";
        name[1] = "Islam";
        name[2] = "Jibon";

        foreach(string names in name)
        {
            Console.WriteLine(names);
        }
    }
}