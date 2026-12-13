using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint1.Task7.V22.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task7.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedValid()
        {
            Assert.AreEqual(1.235, DataService.Calculate(0.5, 0.5), 0.001);
        }
    }
}
