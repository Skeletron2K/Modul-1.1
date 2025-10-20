using System;

namespace Задание_1._1._5
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Проверка возможности получения водительских прав");
            while (true)
            {
                Console.Write("Введите ваш возраст (или 'q' для выхода): ");
                string input = Console.ReadLine();
                if (input.ToLower() == "q")
                {
                    Console.WriteLine("Программа завершена. До свидания!");
                    break;
                }
                if (int.TryParse(input, out int age))
                {
                    if (age >= 18)
                    {
                        Console.WriteLine("Вы можете получить водительские права.\n");
                    }
                    else if (age <=0)
                    {
                        Console.WriteLine("Ещё не родился, а уже права хочешь?\n");
                    }
                    else
                    {
                        Console.WriteLine("К сожалению, вы ещё не можете получить водительские права.\n");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректный возраст.\n");
                }
            }
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
