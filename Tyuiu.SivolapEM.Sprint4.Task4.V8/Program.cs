using Tyuiu.SivolapEM.Sprint4.Task4.V8.Lib;

internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();
        Console.Title = "Спринт #4 | Выполнил: Сиволап Е.М. | ИИПб-25-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4                                                               *");
        Console.WriteLine("* Тема: Двумерные массивы. (ввод с клавиатуры)                            *");
        Console.WriteLine("* Задание #4                                                              *");
        Console.WriteLine("* Вариант #8                                                              *");
        Console.WriteLine("* Выполнил: Сиволап Егор Максимович | ИИПб-25-1                           *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Написать программу, которая заменяет четные элементы двумерного массива *");
        Console.WriteLine("* на 1.                                                                   *");
        Console.WriteLine("*                                                                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        int rows, columns;
        Console.WriteLine("* Введите количество строк: ");
        rows = int.Parse(Console.ReadLine());
        Console.WriteLine("* Введите количество столбцов: ");
        columns = int.Parse(Console.ReadLine());
        int i, j;
        int[,] array = new int[rows, columns];
        for (i = 0; i < rows; i++)
        {
            for (j = 0; j < columns; j++)
            {
                Console.WriteLine($"* Введите {i},{j} элемент массива (от 1 до 6)");
                array[i, j] = int.Parse(Console.ReadLine());
            }
        }
        Console.WriteLine("* Массив: ");
        for (i = 0; i < rows; i++)
        {
            for (j = 0; j < columns; j++)
            {
                Console.Write($"{array[i, j]} \t");

            }
            Console.WriteLine();
        }
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        for (i = 0; i < rows; i++)
        {
            for (j = 0; j < columns; j++)
            {
                Console.Write($"{ds.Calculate(array)[i, j]} \t");
            }
            Console.WriteLine();
        }
    }
}