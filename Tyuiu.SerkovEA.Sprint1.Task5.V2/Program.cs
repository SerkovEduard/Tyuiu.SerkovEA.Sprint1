using Tyuiu.SerkovEA.Sprint1.Task5.V2.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task5.V2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Задание #5 Вариант #2");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите температуру по Фаренгейту"); var f = Convert.ToDouble(Console.ReadLine().Replace(".", ","));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.FahrenheitToСelsius(f));
            Console.Read();
        }
    }
}
