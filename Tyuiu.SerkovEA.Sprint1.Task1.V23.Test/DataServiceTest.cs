using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint1.Task1.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task1.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            Assert.AreEqual(Math.PI, ds.Calculate(2, 1), 0.001);
        }
    }
}
