using Tyuiu.SivolapEM.Sprint4.Task2.V18.Lib;

internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();
        Random rnd = new Random();
        Console.Title = "Спринт #4 | Выполнил: Сиволап Е.М. | ИИПб-25-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4                                                               *");
        Console.WriteLine("* Тема: Одномерные массивы (генератор случайных чисел)                    *");
        Console.WriteLine("* Задание #2                                                              *");
        Console.WriteLine("* Вариант #18                                                             *");
        Console.WriteLine("* Выполнил: Сиволап Егор Максимович | ИИПб-25-1                           *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Написать программу, которая подсчитывает сумму четных элементов         *");
        Console.WriteLine("* массива                                                                 *");
        Console.WriteLine("*                                                                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");

        int len, i;
        Console.WriteLine("* Введите длину массива: ");
        len = int.Parse(Console.ReadLine());
        int[] nums = new int[len];
        for (i = 0; i < len; i++)
        {
            nums[i] = rnd.Next(2, 8);
        }
        Console.WriteLine("* Данный массив: "); ;
        for (i = 0; i < nums.Length; i++)
        {
            Console.Write(nums[i] + "\t");
        }
        Console.WriteLine("\n***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine(ds.Calculate(nums));
    }
}