using System;
using System.Globalization;

namespace FinTrack;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        // Лимитированная память локального журнала MVP
        const int MaxTransactions = 100;
        decimal[] amounts = new decimal[MaxTransactions];
        bool[] isIncome = new bool[MaxTransactions];
        string[] categories = new string[MaxTransactions];
        string[] descriptions = new string[MaxTransactions];
        
        int transactionCount = 0;
        decimal currentBalance = 0m;

        bool isRunning = true;
        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine("=== Локальный журнал транзакций FinTrack CLI ===");
            Console.WriteLine($"Текущий остаток по счету: {currentBalance:N2} ₽");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("1. Зафиксировать транзакцию");
            Console.WriteLine("2. Вывести полную ведомость истории");
            Console.WriteLine("3. Контекстный поиск по примечаниям");
            Console.WriteLine("4. Валидация банковской карты (Алгоритм Луна)");
            Console.WriteLine("0. Завершить сессию");
            Console.Write("\nВыберите пункт меню: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    if (transactionCount >= MaxTransactions)
                    {
                        Console.WriteLine("\nОшибка: достигнут лимит записей в журнале (100 транзакций). Нажмите Enter...");
                        Console.ReadLine();
                        break;
                    }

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

                    // Защита от попытки списания при нулевом балансе
                    if (typeChoice == 2 && currentBalance <= 0)
                    {
                        Console.WriteLine("\nОшибка: на счете недостаточно средств для списания (баланс 0,00 ₽). Сначала выполните начисление. Нажмите Enter...");
                        Console.ReadLine();
                        break;
                    }

                    decimal amount;
                    while (true)
                    {
                        Console.Write("Сумма транзакции (руб.): ");
                        string amountInput = Console.ReadLine()?.Replace(',', '.');
                        if (decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount > 0)
                        {
                            if (typeChoice == 2 && amount > currentBalance)
                            {
                                Console.WriteLine($"Ошибка: недостаточно средств на счете (доступно: {currentBalance:N2} ₽).");
                                continue;
                            }
                            break;
                        }
                        Console.WriteLine("Ошибка: сумма должна быть строго больше нуля.");
                    }

                    Console.Write("Категория: ");
                    string category = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(category))
                    {
                        category = "Без категории";
                    }

                    Console.Write("Примечание: ");
                    string description = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(description))
                    {
                        description = "—";
                    }

                    isIncome[transactionCount] = (typeChoice == 1);
                    amounts[transactionCount] = amount;
                    categories[transactionCount] = category;
                    descriptions[transactionCount] = description;

                    if (isIncome[transactionCount])
                    {
                        currentBalance += amount;
                    }
                    else
                    {
                        currentBalance -= amount;
                    }

                    transactionCount++;
                    Console.WriteLine("\nТранзакция успешно зафиксирована. Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "2":
                    Console.WriteLine("\n=== Полная ведомость истории транзакций ===");
                    if (transactionCount == 0)
                    {
                        Console.WriteLine("История транзакций пока пуста.");
                    }
                    else
                    {
                        Console.WriteLine($"{"№",-4} | {"Тип",-11} | {"Сумма, ₽",14} | {"Категория",-18} | {"Примечание"}");
                        Console.WriteLine(new string('-', 75));

                        for (int i = 0; i < transactionCount; i++)
                        {
                            string typeText = isIncome[i] ? "Начисление" : "Списание";
                            string signedAmount = (isIncome[i] ? "+" : "-") + amounts[i].ToString("N2");
                            Console.WriteLine($"{i + 1,-4} | {typeText,-11} | {signedAmount,14} | {categories[i],-18} | {descriptions[i]}");
                        }
                    }
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    break;

                case "3":
                    Console.Write("\nВведите ключевое слово для поиска по примечаниям: ");
                    string keyword = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(keyword))
                    {
                        Console.WriteLine("Ошибка: ключевое слово не может быть пустым.");
                    }
                    else
                    {
                        Console.WriteLine($"\nРезультаты поиска по запросу «{keyword}»:");
                        bool found = false;

                        for (int i = 0; i < transactionCount; i++)
                        {
                            if (descriptions[i].Contains(keyword, StringComparison.OrdinalIgnoreCase))
                            {
                                string typeText = isIncome[i] ? "Начисление" : "Списание";
                                string signedAmount = (isIncome[i] ? "+" : "-") + amounts[i].ToString("N2");
                                Console.WriteLine($"{i + 1}. [{typeText}] {signedAmount} ₽ | {categories[i]} | {descriptions[i]}");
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
                    string cardInput = Console.ReadLine();

                    bool isValid = IsValidCardNumber(cardInput);
                    Console.WriteLine($"Результат проверки: {(isValid ? "VALID (Карта подлинная)" : "INVALID (Ошибка номера карты)")}");

                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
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

    public static bool IsValidCardNumber(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber)) return false;

        // 1. Замена пробелов и дефисов через Replace
        string cleaned = cardNumber.Replace(" ", "").Replace("-", "");

        // 2. Промышленный лимит длины номера (от 13 до 19 символов)
        if (cleaned.Length < 13 || cleaned.Length > 19)
        {
            return false;
        }

        int sum = 0;
        bool isSecondDigit = false;

        // 3. Цикл for справа налево и перевод char в int через (c - '0')
        for (int i = cleaned.Length - 1; i >= 0; i--)
        {
            char c = cleaned[i];
            if (c < '0' || c > '9')
            {
                return false;
            }

            int digit = c - '0';

            // 4. Удваиваем каждую вторую цифру; если результат > 9, вычитаем 9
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

        // 5. Проверка кратности контрольной суммы 10
        return sum % 10 == 0;
    }
}