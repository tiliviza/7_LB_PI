using System;

namespace Calculator
{
    class Program
    {
        static double A = 0, B = 0;

        static void Main(string[] args)
        {
            Divide();
        }

        static void Divide()
        {
            if (B == 0)
                Console.WriteLine("Ошибка: деление на ноль");
            else
                Console.WriteLine($"A / B = {A / B}");
            Console.ReadKey();
        }
    }
}