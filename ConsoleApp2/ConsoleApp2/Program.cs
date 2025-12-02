using FractionLibrary;
using LeapYearChecker;
using MathOperations;
using MessageDisplay;
using NumberOperations;
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== ПРАКТИЧЕСКОЕ ЗАДАНИЕ: РАБОТА С DLL ===");

        TestTask1();
        TestTask2();
        TestTask3();
        TestTask4();
        TestTask5();

        Console.WriteLine("\n=== ВСЕ ЗАДАНИЯ ВЫПОЛНЕНЫ ===");
        Console.ReadKey();
    }

    static void TestTask1()
    {
        Console.WriteLine("\n--- Задание 1: Отображение сообщений ---");
        Display.ShowMessage("Привет, это тестовое сообщение!");
        Display.ShowWarning("Это предупреждение!");
        Display.ShowError("Это ошибка!");
    }

    static void TestTask2()
    {
        Console.WriteLine("\n--- Задание 2: Проверка високосных годов ---");
        Console.Write("Введите год для проверки: ");
        if (int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine(YearChecker.GetLeapYearInfo(year));

            var leapYears = YearChecker.GetLeapYearsInRange(year, year + 20);
            Console.WriteLine($"Високосные годы с {year} по {year + 20}:");
            Console.WriteLine(string.Join(", ", leapYears));
        }
    }

    static void TestTask3()
    {
        Console.WriteLine("\n--- Задание 3: Операции с тремя числами ---");
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введите третье число: ");
        int c = int.Parse(Console.ReadLine() ?? "0");

        var results = Calculator.CalculateAll(a, b, c);
        Console.WriteLine($"Максимум: {results.max}");
        Console.WriteLine($"Минимум: {results.min}");
        Console.WriteLine($"Сумма: {results.sum}");
        Console.WriteLine($"Среднее: {results.avg:F2}");
    }

    static void TestTask4()
    {
        Console.WriteLine("\n--- Задание 4: Математические операции ---");
        Console.Write("Введите число для анализа: ");
        if (int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine(MathUtils.GetNumberInfo(number));

            Console.WriteLine($"\nДополнительная информация:");
            Console.WriteLine($"Факториал 5: {MathUtils.Factorial(5)}");
            Console.WriteLine($"Число 17 простое? {MathUtils.IsPrime(17)}");
            Console.WriteLine($"Число 24 четное? {MathUtils.IsEven(24)}");
        }
    }

    static void TestTask5()
    {
        Console.WriteLine("\n--- Задание 5: Работа с дробями ---");

        Console.WriteLine("\nСоздание дробей:");
        Fraction fraction1 = new Fraction(3, 4);
        Fraction fraction2 = new Fraction(2, 5);

        Console.WriteLine($"Дробь 1: {fraction1.GetInfo()}");
        Console.WriteLine($"Дробь 2: {fraction2.GetInfo()}");

        Console.WriteLine("\nОперации с дробями:");
        Fraction sum = fraction1.Add(fraction2);
        Fraction difference = fraction1.Subtract(fraction2);
        Fraction product = fraction1.Multiply(fraction2);
        Fraction quotient = fraction1.Divide(fraction2);

        Console.WriteLine($"{fraction1} + {fraction2} = {sum} ≈ {sum.ToDecimal():F3}");
        Console.WriteLine($"{fraction1} - {fraction2} = {difference} ≈ {difference.ToDecimal():F3}");
        Console.WriteLine($"{fraction1} * {fraction2} = {product} ≈ {product.ToDecimal():F3}");
        Console.WriteLine($"{fraction1} / {fraction2} = {quotient} ≈ {quotient.ToDecimal():F3}");

        Console.WriteLine("\nСоздание собственной дроби:");
        try
        {
            Console.Write("Введите числитель: ");
            int numerator = int.Parse(Console.ReadLine() ?? "1");
            Console.Write("Введите знаменатель: ");
            int denominator = int.Parse(Console.ReadLine() ?? "1");

            Fraction customFraction = new Fraction(numerator, denominator);
            Console.WriteLine($"\nВаша дробь: {customFraction.GetInfo()}");
            Console.WriteLine($"Обратная дробь: {customFraction.Reciprocal()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}