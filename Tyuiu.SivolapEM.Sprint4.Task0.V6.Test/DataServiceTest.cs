using Tyuiu.SivolapEM.Sprint4.Task0.V6.Lib;

namespace Tyuiu.SivolapEM.Sprint4.Task0.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExperessions()
        {
            DataService ds = new DataService();
            int[] array = { 1, 6, 3, 7, 5, 4, 2, 7, 8, 9 };
            int expected = 32;

            int actual = ds.GetSumOddArrEl(array);

            Assert.AreEqual(expected, actual);
        }
    }
}
