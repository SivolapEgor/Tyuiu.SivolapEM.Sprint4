using Tyuiu.SivolapEM.Sprint4.Task2.V18.Lib;

namespace Tyuiu.SivolapEM.Sprint4.Task2.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int[] array = { 2, 3, 4, 5, 6 };
            int expected = 48;

            int actual = ds.Calculate(array);

            Assert.AreEqual(expected, actual);
        }
    }
}
