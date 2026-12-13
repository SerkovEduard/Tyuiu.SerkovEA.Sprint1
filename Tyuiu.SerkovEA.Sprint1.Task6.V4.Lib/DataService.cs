using tyuiu.cources.programming.interfaces.Sprint1;
using System;
using System.Collections.Generic;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib
{
    public class DataService : ISprint1Task6V4
    {
        public FindWordsWithDoubleN(string text)
        {
            var words = text.Split(new char[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries); var res = new List<string>(); foreach (var w in words) if (w.ToLower().Contains("нн")) res.Add(w); return string.Join(" ", res);
        }
    }
}
