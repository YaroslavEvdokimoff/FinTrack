using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FinTrack.Diagnostics;
using FinTrack.Events;
using FinTrack.Factories;
using FinTrack.Models;
using FinTrack.Models.Decorators;
using FinTrack.Services;
using FinTrack.Storage;

namespace FinTrack;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack CLI — Финальная версия (Модули 1–10)";

        using FileLogger logger = new();
        using HttpClient httpClient = new();

        IRepository<Account> accountRepository = new InMemoryRepository<Account>();
        Dictionary<string, Account> accountsByName = new(StringComparer.OrdinalIgnoreCase);
        AnalyticsService analyticsService = new();
        JsonStorageService jsonStorage = new("wallet_database.json");
        CurrencyRateService currencyService = new(httpClient);

        Account activeAccount;
        List<Account> savedAccounts = jsonStorage.LoadWalletState();

        if (savedAccounts.Count > 0)
        {
            foreach (var acc in savedAccounts)
            {
                SubscribeToAccountEvents(acc);
                accountRepository.Add(acc);
                accountsByName[acc.Title] = acc;
            }
            activeAccount = savedAccounts[0];
            Console.WriteLine($"Загружено счетов из wallet_database.json: {savedAccounts.Count}. Нажмите Enter...");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("=== Инициализация первого счета FinTrack ===");
            activeAccount = CreateAccountInteractive();
            SubscribeToAccountEvents(activeAccount);
            accountRepository.Add(activeAccount);
            accountsByName[activeAccount.Title] = activeAccount;
        }

        bool isRunning = true;
        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine($"=== FinTrack CLI | Активный счет: {activeAccount.Title} ({activeAccount.Currency}) ===");
            Console.WriteLine($"Режим: {activeAccount.WithdrawalStrategy.StrategyName}");
            if (activeAccount is BankCardDecorator cardAccount)
            {
                Console.WriteLine($"Привязанная карта: {cardAccount.GetMaskedNumber()}");
            }
            Console.WriteLine($"Текущий остаток по счету: {activeAccount.Balance:N2} {activeAccount.Currency}");
            Console.WriteLine($"Всего счетов в системе: {accountsByName.Count}");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("1. Зафиксировать транзакцию");
            Console.WriteLine("2. Вывести полную ведомость истории");
            Console.WriteLine("3. Контекстный поиск по примечаниям");
            Console.WriteLine("4. Валидация банковской карты (Алгоритм Луна)");
            Console.WriteLine("5. Изменить тип счета (смена стратегии)");
            Console.WriteLine("6. Создать новый счет");
            Console.WriteLine("7. Переключить активный счет (поиск по имени)");
            Console.WriteLine("8. Выпустить банковскую карту к текущему счету (Декоратор)");
            Console.WriteLine("9. Аналитика расходов по счету (LINQ)");
            Console.WriteLine("10. Сохранить состояние кошелька в JSON");
            Console.WriteLine("11. Курсы валют ЦБ РФ и оценка капитала в RUB (Async)");
            Console.WriteLine("0. Сохранить и завершить сессию");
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
                        Console.Write($"Сумма транзакции ({activeAccount.Currency}): ");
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
                        decimal balanceBefore = activeAccount.Balance;
                        Transaction transaction = new Transaction(type, amount, category, description);
                        activeAccount.AddTransaction(transaction);

                        Console.WriteLine($"\nТранзакция [{transaction.Id.ToString()[..8]}] успешно зафиксирована.");

                        if (type == TransactionType.Expense && activeAccount.WithdrawalStrategy is CreditWithLimitStrategy && activeAccount.Balance < 0)
                        {
                            decimal actualSpent = balanceBefore - activeAccount.Balance;
                            decimal feeCharged = actualSpent - amount;
                            if (feeCharged > 0)
                            {
                                Console.WriteLine($"Удержана комиссия за овердрафт (1%): {feeCharged:N2} {activeAccount.Currency}");
                            }
                        }
                    }
                    catch (InsufficientFundsException ex)
                    {
                        Console.WriteLine($"\nОтказ в операции: {ex.Message}");
                        logger.LogError($"Withdrawal ({activeAccount.Title})", ex);
                        Console.WriteLine("Инцидент записан в журнал ошибок.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка операции: {ex.Message}");
                        logger.LogError("Transaction", ex);
                    }
                    Console.WriteLine("Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "2":
                    Console.WriteLine("\n=== Полная ведомость истории транзакций ===");
                    IReadOnlyList<Transaction> history = activeAccount.GetHistory();

                    if (history.Count == 0)
                    {
                        Console.WriteLine("История транзакций пока пуста.");
                    }
                    else
                    {
                        Console.WriteLine($"{"№",-4} | {"Дата и время",-16} | {"Тип",-11} | {"Сумма",14} | {"Категория",-18} | {"Примечание"}");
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
                        IReadOnlyList<Transaction> allTransactions = activeAccount.GetHistory();
                        bool found = false;

                        for (int i = 0; i < allTransactions.Count; i++)
                        {
                            Transaction t = allTransactions[i];
                            if (t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                            {
                                bool isIncome = t.Type == TransactionType.Income;
                                string typeText = isIncome ? "Начисление" : "Списание";
                                string signedAmount = (isIncome ? "+" : "-") + t.Amount.ToString("N2");

                                Console.WriteLine($"{i + 1}. [{t.Date:dd.MM.yyyy HH:mm}] [{typeText}] {signedAmount} {activeAccount.Currency} | {t.Category} | {t.Description}");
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
                        activeAccount.ChangeStrategy(newStrategy);
                        Console.WriteLine($"Тип счета успешно изменен на: {activeAccount.WithdrawalStrategy.StrategyName}");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                        logger.LogError("ChangeStrategy", ex);
                    }
                    Console.WriteLine("Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "6":
                    Console.WriteLine("\n=== Создание нового счета ===");
                    Account newAccount = CreateAccountInteractive();
                    if (accountsByName.ContainsKey(newAccount.Title))
                    {
                        Console.WriteLine($"Ошибка: счет с названием «{newAccount.Title}» уже существует.");
                    }
                    else
                    {
                        SubscribeToAccountEvents(newAccount);
                        accountRepository.Add(newAccount);
                        accountsByName[newAccount.Title] = newAccount;
                        activeAccount = newAccount;
                        Console.WriteLine($"Счет «{activeAccount.Title}» ({activeAccount.Currency}) создан и выбран активным.");
                    }
                    Console.WriteLine("Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "7":
                    Console.WriteLine("\n=== Доступные счета ===");
                    foreach (var acc in accountRepository.GetAll())
                    {
                        string cardTag = acc is BankCardDecorator card ? $" | Карта: {card.GetMaskedNumber()}" : "";
                        Console.WriteLine($"- {acc.Title} ({acc.Balance:N2} {acc.Currency}){cardTag}");
                    }
                    Console.Write("\nВведите название счета для переключения: ");
                    string searchTitle = Console.ReadLine() ?? string.Empty;

                    if (accountsByName.TryGetValue(searchTitle, out Account? foundAccount))
                    {
                        activeAccount = foundAccount;
                        Console.WriteLine($"Активный счет переключен на «{activeAccount.Title}».");
                    }
                    else
                    {
                        Console.WriteLine("Счет с таким названием не найден.");
                    }
                    Console.WriteLine("Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "8":
                    Console.WriteLine("\n=== Выпуск банковской карты (Декоратор) ===");
                    Console.Write("Введите номер карты (например, 4111 1111 1111 1111): ");
                    string newCardNumber = Console.ReadLine() ?? string.Empty;

                    try
                    {
                        BankCardDecorator decorated = new BankCardDecorator(activeAccount, newCardNumber);
                        SubscribeToAccountEvents(decorated);
                        activeAccount = decorated;
                        accountsByName[activeAccount.Title] = decorated;

                        accountRepository.Remove(decorated.Id);
                        accountRepository.Add(decorated);

                        Console.WriteLine($"Карта привязана к счету «{activeAccount.Title}»: {decorated.GetMaskedNumber()}");
                    }
                    catch (InvalidCardNumberException ex)
                    {
                        Console.WriteLine($"Ошибка валидации карты: {ex.Message}");
                        logger.LogError($"CardIssue ({activeAccount.Title})", ex);
                        Console.WriteLine("Инцидент записан в журнал ошибок.");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                        logger.LogError("CardIssue", ex);
                    }
                    Console.WriteLine("Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "9":
                    Console.WriteLine($"\n=== Финансовая аналитика по счету «{activeAccount.Title}» (LINQ) ===");
                    IReadOnlyList<Transaction> accTransactions = activeAccount.GetHistory();

                    decimal avgExpense = analyticsService.GetAverageExpense(accTransactions);
                    Dictionary<string, decimal> topCategories = analyticsService.GetTopExpenseCategories(accTransactions, 3);

                    Console.WriteLine($"Средний чек расходной операции: {avgExpense:N2} {activeAccount.Currency}");
                    Console.WriteLine("\nТоп-3 категории расходов:");

                    if (topCategories.Count == 0)
                    {
                        Console.WriteLine("Расходных операций пока нет.");
                    }
                    else
                    {
                        int rank = 1;
                        foreach (var item in topCategories)
                        {
                            Console.WriteLine($"{rank}. {item.Key} — {item.Value:N2} {activeAccount.Currency}");
                            rank++;
                        }
                    }
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    break;

                case "10":
                    try
                    {
                        jsonStorage.SaveWalletState(accountRepository.GetAll());
                        Console.WriteLine("\nСостояние всех счетов успешно сохранено в wallet_database.json.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nОшибка сохранения JSON: {ex.Message}");
                        logger.LogError("JsonSave", ex);
                    }
                    Console.WriteLine("Нажмите Enter...");
                    Console.ReadLine();
                    break;

                case "11":
                    Console.WriteLine("\n=== Запрос актуальных курсов валют ЦБ РФ ===");
                    Console.Write("Введите код валюты (например, USD, EUR, CNY, KZT) или Enter для оценки всех счетов: ");
                    string codeInput = Console.ReadLine() ?? string.Empty;

                    using (CancellationTokenSource cts = new(TimeSpan.FromSeconds(10)))
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(codeInput))
                            {
                                string code = codeInput.Trim().ToUpperInvariant();
                                Console.WriteLine($"Загружаю курс {code}...");
                                decimal rate = await currencyService.GetRateToRubAsync(code, cts.Token);
                                Console.WriteLine($"Курс ЦБ РФ: 1 {code} = {rate:N4} RUB");
                            }

                            Console.WriteLine("\n=== Сводная оценка всех счетов в RUB ===");
                            decimal totalInRub = 0m;

                            foreach (var acc in accountRepository.GetAll())
                            {
                                decimal rateToRub = await currencyService.GetRateToRubAsync(acc.Currency, cts.Token);
                                decimal balanceInRub = acc.Balance * rateToRub;
                                totalInRub += balanceInRub;

                                Console.WriteLine($"- {acc.Title}: {acc.Balance:N2} {acc.Currency} (курс {rateToRub:N4}) = {balanceInRub:N2} RUB");
                            }

                            Console.WriteLine("------------------------------------------------");
                            Console.WriteLine($"Общий капитал по всем счетам: {totalInRub:N2} RUB");
                        }
                        catch (OperationCanceledException ex)
                        {
                            Console.WriteLine("\nПревышено время ожидания ответа от сервера ЦБ РФ.");
                            logger.LogError("CurrencyRateTimeout", ex);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nОшибка при получении курса валют: {ex.Message}");
                            logger.LogError("CurrencyRateFetch", ex);
                        }
                    }
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    break;

                case "0":
                    try
                    {
                        jsonStorage.SaveWalletState(accountRepository.GetAll());
                        Console.WriteLine("Данные сохранены в wallet_database.json.");
                    }
                    catch (Exception ex)
                    {
                        logger.LogError("JsonSaveOnExit", ex);
                    }
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Ошибка: неизвестный пункт меню. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private static void SubscribeToAccountEvents(Account account)
    {
        account.OnTransactionProcessed += (sender, e) =>
        {
            string opType = e.IsExpense ? "Списание" : "Зачисление";
            Console.WriteLine($"[PUSH-УВЕДОМЛЕНИЕ] {opType}: {e.Amount:N2} | Категория: {e.Category}");

            if (e.IsExpense && e.Amount >= 10000m)
            {
                Console.WriteLine("[ВНИМАНИЕ] Зафиксирована крупная расходная операция (от 10 000)!");
            }
        };
    }

    private static Account CreateAccountInteractive()
    {
        Console.Write("Введите название счета (например, Основной, Заначка, Кредитка): ");
        string title = Console.ReadLine() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title)) title = "Основной счет";

        Console.Write("Введите валюту счета (RUB, USD, EUR, CNY — по умолчанию RUB): ");
        string currency = Console.ReadLine() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(currency)) currency = "RUB";

        Console.WriteLine("1. Дебетовый счет (строгий запрет ухода в минус)");
        Console.WriteLine("2. Кредитный счет (овердрафт до 50 000, комиссия 1% при минусе)");

        IWithdrawalStrategy strategy;
        while (true)
        {
            Console.Write("Выберите тип счета (1 или 2): ");
            string accChoice = Console.ReadLine() ?? string.Empty;
            try
            {
                strategy = AccountStrategyFactory.CreateStrategy(accChoice);
                break;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        return new Account(title, 0m, strategy, currency);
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
