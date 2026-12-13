using System;
using Tyuiu.SerkovEA.Sprint1.Task2.V5.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task2.V5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите длину стороны куба: "); int a = Convert.ToInt32(Console.ReadLine()); Console.WriteLine("Площадь: " + DataService.Calculate(a));
            Console.ReadKey();
        }
    }
}
