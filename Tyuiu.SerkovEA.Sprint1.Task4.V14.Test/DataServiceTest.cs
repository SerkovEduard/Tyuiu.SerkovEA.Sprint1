using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint1.Task4.V14.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task4.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            Assert.AreEqual(0.236, ds.Calculate(1, 2), 0.001);
        }
    }
}
