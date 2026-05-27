using System;

namespace Calculator
{
    class Program
    {
        static double A = 0, B = 0;

        static void Main(string[] args)
        {
            InputA();
        }

        static void InputA()
        {
            Console.Write("Введите значение A: ");
            A = double.Parse(Console.ReadLine());
            Console.WriteLine("A сохранено. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}