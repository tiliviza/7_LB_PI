using System;

namespace Calculator
{
    class Program
    {
        static double A = 0, B = 0;

        static void Main(string[] args)
        {
            InputB();
        }

        static void InputB()
        {
            Console.Write("Введите значение B: ");
            B = double.Parse(Console.ReadLine());
            Console.WriteLine("B сохранено. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}