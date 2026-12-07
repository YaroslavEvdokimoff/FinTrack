using System;
using System.Globalization;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        // Настройка кодировки для корректного вывода символа рубля и кириллицы
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack MVP v0.1 — Расчетное ядро";

        Console.WriteLine("=== Финансовое ядро FinTrack MVP ===\n");

        // Практикум студента: заменить Parse на безопасный decimal.TryParse с проверкой на отрицательное число
        decimal currentBalance;
        while (true)
        {
            Console.Write("Введите стартовый остаток по счету (руб.): ");
            string balanceInput = Console.ReadLine()?.Replace(',', '.');

            if (decimal.TryParse(balanceInput, NumberStyles.Number, CultureInfo.InvariantCulture, out currentBalance) && currentBalance >= 0)
            {
                break;
            }
            Console.WriteLine("Ошибка: введите корректное неотрицательное число.\n");
        }

        Console.WriteLine($"Текущий баланс инициализирован: {currentBalance:N2} ₽\n");

        // TODO: 1. Запросить параметры транзакции: тип (1 - Начисление, 2 - Списание), сумму, категорию и примечание.
        int operationType;
        while (true)
        {
            Console.Write("Выберите тип транзакции (1 - Начисление, 2 - Списание): ");
            string typeInput = Console.ReadLine();

            if (int.TryParse(typeInput, out operationType) && (operationType == 1 || operationType == 2))
            {
                break;
            }
            Console.WriteLine("Ошибка: введите 1 (Начисление) или 2 (Списание).\n");
        }

        // TODO: 2. Выполнить валидацию ввода (сумма должна быть строго больше нуля).
        decimal amount;
        while (true)
        {
            Console.Write("Введите сумму транзакции (руб.): ");
            string amountInput = Console.ReadLine()?.Replace(',', '.');

            if (decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount > 0)
            {
                if (operationType == 2 && amount > currentBalance)
                {
                    Console.WriteLine($"Ошибка: недостаточно средств на счете (доступно: {currentBalance:N2} ₽).\n");
                    continue;
                }
                break;
            }
            Console.WriteLine("Ошибка: сумма транзакции должна быть строго больше нуля.\n");
        }

        Console.Write("Введите категорию транзакции: ");
        string category = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(category))
        {
            category = "Без категории";
        }

        Console.Write("Введите примечание к транзакции: ");
        string note = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(note))
        {
            note = "—";
        }

        // TODO: 3. Пересчитать остаток на счете и вывести официальный финансовый чек на экран.
        decimal balanceBefore = currentBalance;
        string operationLabel;

        if (operationType == 1)
        {
            currentBalance += amount;
            operationLabel = "Начисление (+)";
        }
        else
        {
            currentBalance -= amount;
            operationLabel = "Списание (-)";
        }

        Console.WriteLine("\n==========================================");
        Console.WriteLine("       ОФИЦИАЛЬНЫЙ ФИНАНСОВЫЙ ЧЕК         ");
        Console.WriteLine("              FinTrack MVP                ");
        Console.WriteLine("==========================================");
        Console.WriteLine($"Тип операции:      {operationLabel}");
        Console.WriteLine($"Категория:         {category}");
        Console.WriteLine($"Примечание:        {note}");
        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"Баланс до:         {balanceBefore:N2} ₽");
        Console.WriteLine($"Сумма операции:    {amount:N2} ₽");
        Console.WriteLine($"Итоговый остаток:  {currentBalance:N2} ₽");
        Console.WriteLine("==========================================");

        Console.WriteLine("\nДля завершения работы MVP нажмите Enter...");
        Console.ReadLine();
    }
}
