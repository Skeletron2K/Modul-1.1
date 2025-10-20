using System;
namespace Задание_1._1._1
{
class Program
{
    static void Main()
    {
            while (true)
            {
                Console.Write("\nВведите целое число (или 'q' для выхода): ");
                string input = Console.ReadLine();

                if (input.ToLower() == "q")
                    break;

                if (int.TryParse(input, out int number))
                {
                    if (number % 2 == 0)
                        Console.WriteLine($"Число {number} является чётным.");
                    else
                        Console.WriteLine($"Число {number} является нечётным.");
                }
                else
                {
                    Console.WriteLine("Ошибка: введено не целое число.");
                }
            }
        }
}
}