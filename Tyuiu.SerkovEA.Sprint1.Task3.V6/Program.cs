using Tyuiu.SerkovEA.Sprint1.Task3.V6.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task3.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнил: Серков Е. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в С#                                        *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #6                                                             *");
            Console.WriteLine("* Выполнил: Серков Егор Алексеевич | НТм25-1                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая вычисления стоимости поездки на автомобиле на дачу *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите расстояние до дачи (км)"); var d = Convert.ToDouble(Console.ReadLine().Replace(".", ",")); Console.WriteLine("Введите расход бензина"); var c = Convert.ToDouble(Console.ReadLine().Replace(".", ",")); Console.WriteLine("Введите цену литра"); var p = Convert.ToDouble(Console.ReadLine().Replace(".", ","));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.TravelCost(d, c, p));

            Console.Read();
        }
    }
}
