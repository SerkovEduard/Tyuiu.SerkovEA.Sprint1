using Tyuiu.SerkovEA.Sprint1.Task1.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task1.V23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Задание #1 Вариант #23");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите x"); var x = Convert.ToDouble(Console.ReadLine().Replace(".", ",")); Console.WriteLine("Введите y"); var y = Convert.ToDouble(Console.ReadLine().Replace(".", ","));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.Calculate(x, y));
            Console.Read();
        }
    }
}
