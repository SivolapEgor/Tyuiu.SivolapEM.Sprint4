using Tyuiu.SivolapEM.Sprint4.Task7.V10.Lib;

namespace Tyuiu.SivolapEM.Sprint4.Task7.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int n, m;
            n = 3; m = 4;
            string value = "264795863157";
            int wait = 37;
            int res = ds.Calculate(n, m, value);
            Assert.AreEqual(wait, res);
        }
    }
}
