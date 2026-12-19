using System;

class Program
{
    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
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

            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Ошибка: введите число.");
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;
                case 1:
                    Console.Write("Введите первое число: ");
                    double a = double.Parse(Console.ReadLine()!);
                    Console.Write("Введите второе число: ");
                    double b = double.Parse(Console.ReadLine()!);
                    Console.WriteLine($"Результат: {Add(a, b)}");
                    break;
                case 2:
                case 3:
                case 4:
                    Console.WriteLine("Функция ещё не реализована");
                    break;
                default:
                    Console.WriteLine("Ошибка: неверный пункт меню.");
                    break;
            }
        }
    }
}