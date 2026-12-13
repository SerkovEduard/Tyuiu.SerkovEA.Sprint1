using Tyuiu.SerkovEA.Sprint1.Task0.V27.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task0.V27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Задание #0 Вариант #27");
            Console.WriteLine("***************************************************************************");

            

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.Calculate());
            Console.Read();
        }
    }
}
