using System;

class Program
{
    static void Main()
    {
        bool X = false;
        bool Y = true;
        bool Z = false;

        bool a = X && !(Z || Y) || !Z;
        bool b = !X || X && (Y || Z);
        bool c = (X || Y && !Z) && Z;

        Console.WriteLine("a) " + (a ? 1 : 0));
        Console.WriteLine("б) " + (b ? 1 : 0));
        Console.WriteLine("в) " + (c ? 1 : 0));
    }
}
