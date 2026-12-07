using System;

namespace Module01_Warmup;

internal class WarmupSumDigits
{
    public static int SumDigits(int number)
    {
        number = Math.Abs(number);
        int sum = 0;

        while (number > 0)
        {
            sum += number % 10;
            number /= 10;
        }

        return sum;
    }

    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите любое целое число: ");
        int inputNumber = int.Parse(Console.ReadLine());

        int result = SumDigits(inputNumber);
        Console.WriteLine($"Сумма цифр числа {inputNumber}: {result}");

        Console.ReadLine();
    }
}