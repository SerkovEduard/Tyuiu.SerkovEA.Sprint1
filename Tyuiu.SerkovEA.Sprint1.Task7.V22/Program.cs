using System;
using Tyuiu.SerkovEA.Sprint1.Task7.V22.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task7.V22
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите x: "); double x = Convert.ToDouble(Console.ReadLine()); Console.Write("Введите y: "); double y = Convert.ToDouble(Console.ReadLine()); Console.WriteLine("Результат: " + DataService.Calculate(x, y));
            Console.ReadKey();
        }
    }
}
