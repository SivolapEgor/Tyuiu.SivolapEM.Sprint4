using Tyuiu.SivolapEM.Sprint4.Task5.V18.Lib;

namespace Tyuiu.SivolapEM.Sprint4.Task5.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int[,] array = { { -1, 2, 3 },
                             {4,-5,6 },
                             {7,-8,-9 } };
            int[,] waitArray = { { 0, 2, 3 },
                             {4,0,6 },
                             {7,0,0 } };
            array = ds.Calculate(array);
            CollectionAssert.AreEqual(waitArray, array);
        }
    }
}
