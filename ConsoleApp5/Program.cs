using System;

namespace ConsoleApp5
{
    internal class Program
    {
        static double Add(double a, double b) => a + b;

        static double Subtract(double a, double b) => a - b;

        static double Multiply(double a, double b) => a * b;

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль невозможно.");
                return double.NaN;
            }
            return a / b;
        }

        static bool TryReadNumber(string prompt, out double value)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!double.TryParse(input, out value))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return false;
            }
            return true;
        }

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("=== Calculator ===");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string? choiceInput = Console.ReadLine();
                if (!int.TryParse(choiceInput, out int choice))
                {
                    Console.WriteLine("Ошибка: введите число.");
                    continue;
                }

                if (choice == 0)
                {
                    return;
                }

                if (choice < 1 || choice > 4)
                {
                    Console.WriteLine("Ошибка: неверный пункт меню.");
                    continue;
                }

                if (!TryReadNumber("Введите первое число: ", out double a))
                    continue;

                if (!TryReadNumber("Введите второе число: ", out double b))
                    continue;

                double result = choice switch
                {
                    1 => Add(a, b),
                    2 => Subtract(a, b),
                    3 => Multiply(a, b),
                    4 => Divide(a, b),
                    _ => double.NaN
                };

                if (!double.IsNaN(result))
                {
                    Console.WriteLine($"Результат: {result}");
                }
            }
        }
    }
}