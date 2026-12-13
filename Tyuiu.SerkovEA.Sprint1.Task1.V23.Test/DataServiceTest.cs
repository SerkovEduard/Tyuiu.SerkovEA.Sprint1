using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint1.Task1.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task1.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedValid()
        {
            Assert.AreEqual(Math.PI, DataService.Calculate(2, 1), 0.001);
        }
    }
}
