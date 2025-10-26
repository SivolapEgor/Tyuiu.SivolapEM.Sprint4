using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SivolapEM.Sprint4.Task3.V1.Lib
{
    public class DataService : ISprint4Task3V1
    {
        public int Calculate(int[,] array)
        {
            int i, p;
            p = 0;
            for (i = 0; i < array.GetLength(0); i++)
            {
                p += array[i, 4];
            }
            return p;
        }
    }
}
