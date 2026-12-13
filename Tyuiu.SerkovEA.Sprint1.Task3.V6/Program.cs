using Tyuiu.SerkovEA.Sprint1.Task3.V6.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task3.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Задание #3 Вариант #6");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите расстояние до дачи (км)"); var d = Convert.ToDouble(Console.ReadLine().Replace(".", ",")); Console.WriteLine("Введите расход бензина"); var c = Convert.ToDouble(Console.ReadLine().Replace(".", ",")); Console.WriteLine("Введите цену литра"); var p = Convert.ToDouble(Console.ReadLine().Replace(".", ","));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.TravelCost(d, c, p));
            Console.Read();
        }
    }
}
