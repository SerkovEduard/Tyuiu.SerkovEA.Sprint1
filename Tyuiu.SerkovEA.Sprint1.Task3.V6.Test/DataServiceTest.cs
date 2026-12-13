using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint1.Task3.V6.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task3.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            Assert.AreEqual(74.035, ds.TravelCost(67, 8.5, 6.5), 0.001);
        }
    }
}
