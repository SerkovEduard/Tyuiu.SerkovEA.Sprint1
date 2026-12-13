using System;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib
{
    public class DataService
    {
        public static string Calculate(string text) { var words = text.Split(new char[] { (char)32, (char)44, (char)46, (char)33, (char)63 }, StringSplitOptions.RemoveEmptyEntries); var res = new System.Collections.Generic.List<string>(); foreach (var w in words) if (w.ToLower().Contains("нн")) res.Add(w); return string.Join(" ", res); }
    }
}
