using System;
using Tyuiu.SerkovEA.Sprint1.Task1.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task1.V23
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите x: "); double x = Convert.ToDouble(Console.ReadLine()); Console.Write("Введите a: "); double a = Convert.ToDouble(Console.ReadLine()); Console.WriteLine("Результат: " + DataService.Calculate(x, a));
            Console.ReadKey();
        }
    }
}
