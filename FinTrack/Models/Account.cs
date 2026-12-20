using System;
using System.Collections.Generic;

namespace FinTrack.Models;

public class Account
{
    private readonly List<Transaction> _transactions = new();

    public string Title { get; set; }
    public decimal Balance { get; private set; }
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public Account(string title, decimal initialBalance, IWithdrawalStrategy strategy)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Balance = initialBalance;
        WithdrawalStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public void ChangeStrategy(IWithdrawalStrategy newStrategy)
    {
        if (newStrategy == null)
        {
            throw new ArgumentNullException(nameof(newStrategy), "Новая стратегия не может быть null.");
        }

        WithdrawalStrategy = newStrategy;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;

        decimal tempBalance = Balance;

        if (WithdrawalStrategy.TryWithdraw(ref tempBalance, amount))
        {
            Balance = tempBalance;
            return true;
        }

        return false;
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
