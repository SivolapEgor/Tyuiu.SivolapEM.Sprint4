using Tyuiu.SivolapEM.Sprint4.Task6.V3.Lib;

namespace Tyuiu.SivolapEM.Sprint4.Task6.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string[] array = { "123456", "1", "2", "123142141" };
            Assert.AreEqual(2, ds.Calculate(array));
        }
    }
}
