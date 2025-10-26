using Tyuiu.SivolapEM.Sprint4.Task4.V8.Lib;

namespace Tyuiu.SivolapEM.Sprint4.Task4.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int[,] waitArray = { { 1,5,1,7,3},
                                 { 5,1,1,7,3 },
                                 { 5,5,5,1,5 },
                                 { 1,5,1,1,3 },
                                 { 1,5,1,5,5 } };
            int[,] Array = { { 6,5,6,7,3},
                                 { 5,4,6,7,3 },
                                 { 5,5,5,6,5 },
                                 { 6,5,4,4,3 },
                                 { 4,5,4,5,5 } };
            int[,] resArray = ds.Calculate(Array);
            CollectionAssert.AreEqual(waitArray, resArray);
        }
    }
}
