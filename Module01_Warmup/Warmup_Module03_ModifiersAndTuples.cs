using System;

namespace Module01_Warmup;

public static class CurrencyProcessor
{
    // === ЧАСТЬ 1: Метод, объединяющий ref, in, out и передачу по значению ===
    public static bool TryExchangeWithModifiers(
        ref decimal sourceBalance, 
        ref decimal targetBalance, 
        in decimal amount, 
        double rate, // Передача по значению (копирование 8 байт)
        out decimal fee, 
        out decimal convertedAmount)
    {
        // TODO: 1. Рассчитать fee (1.5% от amount) и convertedAmount (amount / (decimal)rate).
        decimal calculatedFee = amount * 0.015m;
        decimal calculatedConverted = amount / (decimal)rate;

        // TODO: 2. Проверить овердрафт: если (amount + fee > sourceBalance), сбросить out в 0m и вернуть false.
        if (amount + calculatedFee > sourceBalance)
        {
            fee = 0m;
            convertedAmount = 0m;
            return false;
        }

        // TODO: 3. Если денег хватает, уменьшить sourceBalance, увеличить targetBalance и вернуть true.
        sourceBalance -= (amount + calculatedFee);
        targetBalance += calculatedConverted;
        fee = calculatedFee;
        convertedAmount = calculatedConverted;
        return true;
    }

    // === ЧАСТЬ 2: Метод, возвращающий именованный Кортеж ===
    public static (bool IsSuccess, decimal SystemFee, decimal TargetAmount, decimal LeftoverBalance) CalculateExchangeWithTuple(
        decimal sourceBalance, 
        decimal amount, 
        double rate)
    {
        // TODO: 4. Реализовать чистый расчет без ref/in/out. Упаковать результаты в круглые скобки и вернуть.
        decimal systemFee = amount * 0.015m;

        if (amount + systemFee > sourceBalance)
        {
            return (false, 0m, 0m, sourceBalance);
        }

        decimal targetAmount = amount / (decimal)rate;
        decimal leftoverBalance = sourceBalance - (amount + systemFee);

        return (true, systemFee, targetAmount, leftoverBalance);
    }
}

internal class WarmupModifiersAndTuples
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Управление памятью: все типы параметров и Tuples";

        double currentExchangeRate = 95.5; // Тип double (8 байт)

        // Данные для Теста №1
        decimal rub1 = 15000m;
        decimal usd1 = 0m;

        Console.WriteLine("=== ТЕСТ 1: Использование модификаторов параметров ===");
        if (CurrencyProcessor.TryExchangeWithModifiers(ref rub1, ref usd1, 9550m, currentExchangeRate, out decimal fee1, out decimal conv1))
        {
            Console.WriteLine($"[OUT] Успех! Комиссия (out): {fee1:N2} ₽, Зачислено (out): {conv1:N2}");
            Console.WriteLine($"Счета в Main обновлены -> RUB: {rub1:N2} ₽, USD: {usd1:N2}");
        }

        Console.WriteLine("\n------------------------------------------------\n");

        // Данные для Теста №2
        decimal rub2 = 15000m;
        decimal usd2 = 0m;

        Console.WriteLine("=== ТЕСТ 2: Использование именованного кортежа ===");
        var result = CurrencyProcessor.CalculateExchangeWithTuple(rub2, 9550m, currentExchangeRate);
        
        if (result.IsSuccess)
        {
            rub2 = result.LeftoverBalance;
            usd2 += result.TargetAmount;
            Console.WriteLine($"[TUPLE] Успех! Комиссия: {result.SystemFee:N2} ₽, Зачислено: {result.TargetAmount:N2}");
            Console.WriteLine($"Счета в Main обновлены -> RUB: {rub2:N2} ₽, USD: {usd2:N2}");
        }

        Console.ReadLine();
    }
}