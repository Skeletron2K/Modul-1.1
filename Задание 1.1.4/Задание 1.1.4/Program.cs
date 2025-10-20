using System;
using System.Linq;

namespace Задание_1._1._4
{
    class Program
    {
        static void Main()
        {
            // Создаем генератор случайных чисел
            Random random = new Random();

            // Создаем и заполняем массив из 20 случайных чисел
            int[] numbers = new int[20];
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 101);
            }

            // Выводим массив
            Console.WriteLine("Сгенерированный массив:");
            Console.WriteLine(string.Join(" ", numbers));

            // Находим минимальное и максимальное значения с помощью LINQ
            int min = numbers.Min();
            int max = numbers.Max();

            // Выводим результаты
            Console.WriteLine($"Минимальное значение в массиве: {min}");
            Console.WriteLine($"Максимальное значение в массиве: {max}");

            // Ожидание нажатия клавиши перед закрытием
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
