using System;
using System.Collections.Generic;
using System.Globalization;
using FinTrack.Factories;
using FinTrack.Models;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack CLI — Паттерны Стратегия и Фабрика";

        Console.WriteLine("=== Инициализация счета FinTrack ===");
        Console.WriteLine("1. Дебетовый счет (строгий запрет ухода в минус)");
        Console.WriteLine("2. Кредитный счет (овердрафт до 50 000 ₽, комиссия 1% при минусе)");

        IWithdrawalStrategy initialStrategy;
        while (true)
        {
            Console.Write("\nВыберите тип счета (1 или 2): ");
            string accChoice = Console.ReadLine() ?? string.Empty;
            try
            {
                initialStrategy = AccountStrategyFactory.CreateStrategy(accChoice);
                break;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        Account account = new Account("Основной счет", 0m, initialStrategy);

        bool isRunning = true;
        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine($"=== FinTrack CLI | {account.Title} ===");
            Console.WriteLine($"Режим: {account.WithdrawalStrategy.StrategyName}");
            Console.WriteLine($"Текущий остаток по счету: {account.Balance:N2} ₽");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("1. Зафиксировать транзакцию");
            Console.WriteLine("2. Вывести полную ведомость истории");
            Console.WriteLine("3. Контекстный поиск по примечаниям");
            Console.WriteLine("4. Валидация банковской карты (Алгоритм Луна)");
            Console.WriteLine("5. Изменить тип счета (смена стратегии)");
            Console.WriteLine("0. Завершить сессию");
            Console.Write("\nВыберите пункт меню: ");

            string choice = Console.ReadLine() ?? string.Empty;
            switch (choice)
            {
                case "1":
                    int typeChoice;
                    while (true)
                    {
                        Console.Write("Тип транзакции (1 - Начисление, 2 - Списание): ");
                        if (int.TryParse(Console.ReadLine(), out typeChoice) && (typeChoice == 1 || typeChoice == 2))
                        {
                            break;
                        }
                        Console.WriteLine("Ошибка: введите 1 (Начисление) или 2 (Списание).");
                    }

                    TransactionType type = typeChoice == 1 ? TransactionType.Income : TransactionType.Expense;

                    decimal amount;
                    while (true)
                    {
                        Console.Write("Сумма транзакции (руб.): ");
                        string amountInput = (Console.ReadLine() ?? string.Empty).Replace(',', '.');
                        if (decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount > 0)
                        {
                            break;
                        }
                        Console.WriteLine("Ошибка: сумма должна быть строго больше нуля.");
                    }

                    Console.Write("Категория: ");
                    string category = Console.ReadLine() ?? string.Empty;

                    Console.Write("Примечание: ");
                    string description = Console.ReadLine() ?? string.Empty;

                    try
                    {
                        decimal balanceBefore = account.Balance;
                        Transaction transaction = new Transaction(type, amount, category, description);
                        account.AddTransaction(transaction);

                        Console.WriteLine($"\nТранзакция [{transaction.Id.ToString()[..8]}] успешно зафиксирована.");

                        if (type == TransactionType.Expense && account.WithdrawalStrategy is CreditWithLimitStrategy && account.Balance < 0)
                        {
                            decimal actualSpent = balanceBefore - account.Balance;
                            decimal feeCharged = actualSpent - amount;
                            if (feeCharged > 0)
                            {
                                Console.WriteLine($"Удержана комиссия за овердрафт (1%): {feeCharged:N2} ₽");
                            }
                        }
                        Console.WriteLine("Нажмите Enter...");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка операции: {ex.Message}\nНажмите Enter...");
                    }
                    Console.ReadLine();
                    break;

                case "2":
                    Console.WriteLine("\n=== Полная ведомость истории транзакций ===");
                    IReadOnlyList<Transaction> history = account.GetHistory();

                    if (history.Count == 0)
                    {
                        Console.WriteLine("История транзакций пока пуста.");
                    }
                    else
                    {
                        Console.WriteLine($"{"№",-4} | {"Дата и время",-16} | {"Тип",-11} | {"Сумма, ₽",14} | {"Категория",-18} | {"Примечание"}");
                        Console.WriteLine(new string('-', 95));

                        for (int i = 0; i < history.Count; i++)
                        {
                            Transaction t = history[i];
                            bool isIncome = t.Type == TransactionType.Income;
                            string typeText = isIncome ? "Начисление" : "Списание";
                            string signedAmount = (isIncome ? "+" : "-") + t.Amount.ToString("N2");

                            Console.WriteLine($"{i + 1,-4} | {t.Date:dd.MM.yyyy HH:mm} | {typeText,-11} | {signedAmount,14} | {t.Category,-18} | {t.Description}");
                        }
                    }
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    break;

                case "3":
                    Console.Write("\nВведите ключевое слово для поиска по примечаниям: ");
                    string keyword = Console.ReadLine() ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(keyword))
                    {
                        Console.WriteLine("Ошибка: ключевое слово не может быть пустым.");
                    }
                    else
                    {
                        Console.WriteLine($"\nРезультаты поиска по запросу «{keyword}»:");
                        IReadOnlyList<Transaction> allTransactions = account.GetHistory();
                        bool found = false;

                        for (int i = 0; i < allTransactions.Count; i++)
                        {
                            Transaction t = allTransactions[i];
                            if (t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                            {
                                bool isIncome = t.Type == TransactionType.Income;
                                string typeText = isIncome ? "Начисление" : "Списание";
                                string signedAmount = (isIncome ? "+" : "-") + t.Amount.ToString("N2");

                                Console.WriteLine($"{i + 1}. [{t.Date:dd.MM.yyyy HH:mm}] [{typeText}] {signedAmount} ₽ | {t.Category} | {t.Description}");
                                found = true;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Совпадений не найдено.");
                        }
                    }
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    break;

                case "4":
                    Console.WriteLine("\n=== Криптографический валидатор карт (ISO/IEC 7812) ===");
                    Console.Write("Введите номер банковской карты для проверки: ");
                    string cardInput = Console.ReadLine() ?? string.Empty;

                    bool isValid = IsValidCardNumber(cardInput);
                    Console.WriteLine($"Результат проверки: {(isValid ? "VALID (Карта подлинная)" : "INVALID (Ошибка номера карты)")}");

                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    break;

                case "5":
                    Console.WriteLine("\n=== Смена типа счета ===");
                    Console.WriteLine("1. Дебетовый счет (без овердрафта)");
                    Console.WriteLine("2. Кредитный счет (овердрафт до 50 000 ₽, комиссия 1%)");
                    Console.Write("Выберите новый тип счета (1 или 2): ");
                    string newChoice = Console.ReadLine() ?? string.Empty;

                    try
                    {
                        IWithdrawalStrategy newStrategy = AccountStrategyFactory.CreateStrategy(newChoice);
                        account.ChangeStrategy(newStrategy);
                        Console.WriteLine($"Тип счета успешно изменен на: {account.WithdrawalStrategy.StrategyName}");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    Console.WriteLine("Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "0":
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Ошибка: неизвестный пункт меню. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    public static bool IsValidCardNumber(string? cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber)) return false;

        string cleaned = cardNumber.Replace(" ", "").Replace("-", "");

        if (cleaned.Length < 13 || cleaned.Length > 19)
        {
            return false;
        }

        int sum = 0;
        bool isSecondDigit = false;

        for (int i = cleaned.Length - 1; i >= 0; i--)
        {
            char c = cleaned[i];
            if (c < '0' || c > '9')
            {
                return false;
            }

            int digit = c - '0';

            if (isSecondDigit)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            isSecondDigit = !isSecondDigit;
        }

        return sum % 10 == 0;
    }
}
