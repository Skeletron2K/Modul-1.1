using System;
namespace Задание_1._1._2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Программа для вычисления площади круга");
            Console.WriteLine("Введите радиус круга (или 'q' для выхода):");

            while (true)
            {
                Console.Write("Радиус: ");
                string input = Console.ReadLine();

                // Проверяем, не хочет ли пользователь выйти
                if (input.ToLower() == "q")
                {
                    Console.WriteLine("Программа завершена. До свидания!");
                    break;
                }

                // Проверяем, является ли ввод числом
                if (double.TryParse(input, out double radius))
                {
                    // Проверяем, что радиус неотрицательный
                    if (radius >= 0)
                    {
                        // Вычисляем площадь круга: π * r²
                        double area = Math.PI * Math.Pow(radius, 2);

                        // Выводим результат с округлением до 2 знаков после запятой
                        Console.WriteLine($"Площадь круга с радиусом {radius} равна {area:F2}\n");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: радиус не может быть отрицательным.\n");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введено не число. Для выхода введите 'q'\n");
                }
            }

            // Ожидание нажатия клавиши перед закрытием (после выхода из цикла)
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}