using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedValid()
        {
            Assert.AreEqual("ванна", DataService.Calculate("Я пошел в ванна"));
        }
    }
}
