using System;

namespace Calculator
{
    class Program
    {
        static double A = 0, B = 0;

        static void Main(string[] args)
        {
            Add();
        }

        static void Add()
        {
            Console.WriteLine($"A + B = {A + B}");
            Console.ReadKey();
        }
    }
}