using System;
using Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите текст: "); string text = Console.ReadLine(); Console.WriteLine("Слова с нн: " + DataService.Calculate(text));
            Console.ReadKey();
        }
    }
}
