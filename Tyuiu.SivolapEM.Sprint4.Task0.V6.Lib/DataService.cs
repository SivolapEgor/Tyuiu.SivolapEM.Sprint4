using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.SivolapEM.Sprint4.Task0.V6.Lib
{
    public class DataService : ISprint4Task0V6
    {
        public int GetSumOddArrEl(int[] array)
        {
            if (array == null || array.Length == 0)
            {
                return 0;
            }

            int sum = 0;
            foreach (int element in array)
            {
                if (element % 2 != 0)
                {
                    sum += element;
                }
            }
            return sum;
        }
    }
}
