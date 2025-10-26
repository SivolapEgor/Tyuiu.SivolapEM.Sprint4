using Tyuiu.SivolapEM.Sprint4.Task5.V18.Lib;

internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();
        Random rnd = new Random();
        Console.Title = "Спринт #4 | Выполнил: Сиволап Е.М. | ИИПб-25-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4                                                               *");
        Console.WriteLine("* Тема: Двумерные массивы. (генератор случайных чисел)                    *");
        Console.WriteLine("* Задание #5                                                              *");
        Console.WriteLine("* Вариант #18                                                             *");
        Console.WriteLine("* Выполнил: Сиволап Егор Максимович | ИИПб-25-1                           *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Написать программу, которая заменяет отрицательные элементы двумерного  *");
        Console.WriteLine("* массива на 0.                                                           *");
        Console.WriteLine("*                                                                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        int rows, columns;
        Console.WriteLine("* Введите количество строк в матрице");
        rows = int.Parse(Console.ReadLine());
        Console.WriteLine("* Введите количество столбцов в матрице");
        columns = int.Parse(Console.ReadLine());
        int i, j;
        int[,] matrix = new int[rows, columns];
        for (i = 0; i < rows; i++)
        {
            for (j = 0; j < columns; j++)
            {
                matrix[i, j] = rnd.Next(-6, 7);
            }
        }
        Console.WriteLine("* Матрица: ");
        for (i = 0; i < rows; i++)
        {
            for (j = 0; j < columns; j++)
            {
                Console.Write($"{matrix[i, j]} \t");
            }
            Console.WriteLine();
        }
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        matrix = ds.Calculate(matrix);
        for (i = 0; i < rows; i++)
        {
            for (j = 0; j < columns; j++)
            {
                Console.Write($"{matrix[i, j]} \t");
            }
            Console.WriteLine();
        }
    }
}