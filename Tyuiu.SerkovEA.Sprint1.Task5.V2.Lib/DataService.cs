using tyuiu.cources.programming.interfaces.Sprint1;
using System;
using System.Collections.Generic;

namespace Tyuiu.SerkovEA.Sprint1.Task5.V2.Lib
{
    public class DataService : ISprint1Task5V2
    {
        public int FahrenheitToСelsius(double f)
        {
            return Convert.ToInt32((f - 32) * 5 / 9);
        }
    }
}
