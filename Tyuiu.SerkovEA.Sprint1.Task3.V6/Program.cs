using System;
using Tyuiu.SerkovEA.Sprint1.Task3.V6.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task3.V6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Расстояние (км): "); double d = Convert.ToDouble(Console.ReadLine()); Console.Write("Расход (л/100км): "); double c = Convert.ToDouble(Console.ReadLine()); Console.Write("Цена (руб): "); double p = Convert.ToDouble(Console.ReadLine()); Console.WriteLine("Стоимость: " + DataService.Calculate(d, c, p));
            Console.ReadKey();
        }
    }
}
