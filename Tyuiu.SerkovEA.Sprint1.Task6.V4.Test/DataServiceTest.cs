using Tyuiu.SerkovEA.Sprint1.Task6.V4.Lib;

namespace Tyuiu.SerkovEA.Sprint1.Task6.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            Assert.AreEqual("ванна", ds.FindWordsWithDoubleN("Я пошел в ванна"));
        }
    }
}
