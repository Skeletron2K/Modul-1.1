using System;
namespace Задание_1._1._3
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Программа для форматирования имени и фамилии");
            Console.WriteLine("Введите данные (или 'q' для выхода):");

            while (true)
            {
                // Запрос имени
                Console.Write("Имя: ");
                string firstName = Console.ReadLine();

                // Проверка на выход
                if (firstName.ToLower() == "q")
                {
                    Console.WriteLine("Программа завершена. До свидания!");
                    break;
                }

                // Запрос фамилии
                Console.Write("Фамилия: ");
                string lastName = Console.ReadLine();

                // Проверка на выход
                if (lastName.ToLower() == "q")
                {
                    Console.WriteLine("Программа завершена. До свидания!");
                    break;
                }

                // Проверка на пустые значения
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                {
                    Console.WriteLine("Ошибка: имя и фамилия не могут быть пустыми.\n");
                }
                else
                {
                    // Вывод в формате «Фамилия, Имя»
                    Console.WriteLine($"Результат: {lastName}, {firstName}\n");
                }
            }

            // Ожидание нажатия клавиши перед закрытием
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
