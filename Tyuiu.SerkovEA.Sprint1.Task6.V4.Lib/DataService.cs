using System;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib
{
    public class DataService : ISprint1_Task6_V4
    {
        public static string Calculate(string text) { var words = text.Split(new char[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries); var res = new List<string>(); foreach (var w in words) if (w.ToLower().Contains("нн")) res.Add(w); return string.Join(" ", res); }
    }
}

