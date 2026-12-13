using System;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.SerkovEA.Sprint1.Task3.V6.Lib
{
    public class DataService
    {
        public static double Calculate(double d, double c, double p) { return Math.Round((d / 100.0) * c * p * 2, 3); }
    }
}
