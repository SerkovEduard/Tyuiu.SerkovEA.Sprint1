using tyuiu.cources.programming.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.SerkovEA.Sprint1.Task4.V14.Lib
{
    public class DataService : ISprint1_Task4_V14 : ISprint1_Task4_V14
    {
        public static double Calculate(double x, double y) { return Math.Round(Math.Sqrt(7 + Math.Abs(x - y)) / (3 * x * y * y), 3); }
    }
}


