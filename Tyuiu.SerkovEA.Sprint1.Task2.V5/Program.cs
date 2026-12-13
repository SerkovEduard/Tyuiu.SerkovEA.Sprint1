using Tyuiu.SerkovEA.Sprint1.Task2.V5.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task2.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Задание #2 Вариант #5");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите длину стороны куба"); var a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.CalculateSideSquare(a));
            Console.Read();
        }
    }
}
