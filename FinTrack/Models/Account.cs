using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    // Полное скрытие внутренней коллекции от внешнего изменения
    private readonly List<Transaction> _transactions = new();

    public string Title { get; set; }

    // Баланс защищен инкапсуляцией — извне его изменить нельзя, только прочитать
    public decimal Balance { get; private set; }

    public Account(string title, decimal initialBalance = 0m)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Основной счет" : title;
        Balance = initialBalance;
    }

    public void AddTransaction(Transaction transaction)
    {
        if (transaction == null)
        {
            throw new ArgumentNullException(nameof(transaction), "Транзакция не может быть null.");
        }

        if (transaction.Type == TransactionType.Expense && transaction.Amount > Balance)
        {
            throw new InvalidOperationException($"Недостаточно средств на счете (доступно: {Balance:N2} ₽).");
        }

        _transactions.Add(transaction);

        if (transaction.Type == TransactionType.Income)
        {
            Balance += transaction.Amount;
        }
        else
        {
            Balance -= transaction.Amount;
        }
    }

    // Безопасный возврат коллекции только для чтения
    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
