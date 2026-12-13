using Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Задание #6 Вариант #4");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите текст"); var text = Console.ReadLine();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.CheckDoubleN(text));
            Console.Read();
        }
    }
}
