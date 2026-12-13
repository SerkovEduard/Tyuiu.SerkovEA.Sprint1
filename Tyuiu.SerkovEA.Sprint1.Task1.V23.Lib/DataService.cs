using tyuiu.cources.programming.interfaces.Sprint1;
using System;
using System.Collections.Generic;

namespace Tyuiu.SerkovEA.Sprint1.Task1.V23.Lib
{
    public class DataService : ISprint1Task1V23
    {
        public double Calculate(double x, double y)
        {
            return Math.Round((x * Math.PI) / (2 * y), 2);

        }
    }
}
