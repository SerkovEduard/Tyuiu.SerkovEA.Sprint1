using tyuiu.cources.programming.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.SerkovEA.Sprint1.Task7.V22.Lib
{
    public class DataService : ISprint1_Task7_V22 : ISprint1_Task7_V22
    {
        public static double Calculate(double x, double y) { double tanX = Math.Tan(x); double cotX = 1.0 / tanX; return Math.Round(Math.Pow(1 - tanX, cotX) + Math.Cos(x - y), 3); }
    }
}


