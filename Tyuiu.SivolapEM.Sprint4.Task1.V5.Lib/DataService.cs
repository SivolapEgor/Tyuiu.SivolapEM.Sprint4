using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SivolapEM.Sprint4.Task1.V5.Lib
{
    public class DataService : ISprint4Task1V5
    {
        public int Calculate(int[] array)
        {
            if (array == null || array.Length == 0)
            {
                return 0;
            }

            int sum = 0;
            foreach (int number in array)
            {
                if (number % 2 == 0)
                {
                    sum += number;
                }
            }
            return sum;
        }
    }
}
