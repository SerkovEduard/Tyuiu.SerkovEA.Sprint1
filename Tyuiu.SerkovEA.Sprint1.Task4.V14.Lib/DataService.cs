using tyuiu.cources.programming.interfaces.Sprint1;
using System;
using System.Collections.Generic;

namespace Tyuiu.SerkovEA.Sprint1.Task4.V14.Lib
{
    public class DataService : ISprint1Task4V14
    {
        public double Calculate(double x, double y)
        {
            return Math.Round(Math.Sqrt(7 + Math.Abs(x - y)) / (3 * x * y * y), 3);
        }
    }
}
