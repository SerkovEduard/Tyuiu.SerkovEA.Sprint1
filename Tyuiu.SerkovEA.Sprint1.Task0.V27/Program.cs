using System;
using Tyuiu.SerkovEA.Sprint1.Task0.V27.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task0.V27
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Вычисление выражения 5*2 + 4*3"); Console.WriteLine("Результат: " + DataService.Calculate());
            Console.ReadKey();
        }
    }
}
