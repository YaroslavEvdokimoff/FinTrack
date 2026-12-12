using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    private readonly List<Transaction> _transactions = new();

    public string Title { get; set; }
    public decimal Balance { get; protected set; }

    public Account(string title, decimal initialBalance = 0m)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Базовый счет" : title;
        Balance = initialBalance;
    }

    public virtual bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;
        Balance -= amount;
        return true;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0) Balance += amount;
    }

    public void AddTransaction(Transaction transaction)
    {
        if (transaction == null)
        {
            throw new ArgumentNullException(nameof(transaction), "Транзакция не может быть null.");
        }

        if (transaction.Type == TransactionType.Income)
        {
            Deposit(transaction.Amount);
            _transactions.Add(transaction);
        }
        else
        {
            if (!Withdraw(transaction.Amount))
            {
                throw new InvalidOperationException("Операция отклонена: недостаточно средств или превышен кредитный лимит.");
            }
            _transactions.Add(transaction);
        }
    }

    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
