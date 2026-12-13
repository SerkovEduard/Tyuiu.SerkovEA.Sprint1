using System;
using Tyuiu.SerkovEA.Sprint1.Task5.V2.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task5.V2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите t по Фаренгейту: "); double f = Convert.ToDouble(Console.ReadLine()); Console.WriteLine("По Цельсию: " + DataService.Calculate(f));
            Console.ReadKey();
        }
    }
}
