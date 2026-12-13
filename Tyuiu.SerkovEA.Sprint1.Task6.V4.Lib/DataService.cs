using tyuiu.cources.programming.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib
{
    public class DataService : ISprint1_Task6_V4 : ISprint1_Task6_V4
    {
        public static string Calculate(string text) { var words = text.Split(new char[] { (char)32, (char)44, (char)46, (char)33, (char)63 }, StringSplitOptions.RemoveEmptyEntries); var res = new System.Collections.Generic.List<string>(); foreach (var w in words) if (w.ToLower().Contains("РЅРЅ")) res.Add(w); return string.Join(" ", res); }
    }
}


