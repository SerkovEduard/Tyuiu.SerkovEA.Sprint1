using tyuiu.cources.programming.interfaces.Sprint1;
using System;
using System.Collections.Generic;

namespace Tyuiu.SerkovEA.Sprint1.Task7.V22.Lib
{
    public class DataService : ISprint1Task7V22
    {
        public double Calculate(double x, double y)
        {
            double tanX = Math.Tan(x); double cotX = 1.0 / tanX; return Math.Round(Math.Pow(1 - tanX, cotX) + Math.Cos(x - y), 3);
        }
    }
}
