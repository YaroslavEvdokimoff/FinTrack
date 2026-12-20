using System;
using System.Collections.Generic;
using FinTrack.Diagnostics;
using FinTrack.Events;
using FinTrack.Storage;

namespace FinTrack.Models;

public class Account : IEntity
{
    private readonly List<Transaction> _transactions = new();

    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; }
    public decimal Balance { get; private set; }
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public event EventHandler<TransactionEventArgs>? OnTransactionProcessed;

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
            OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(transaction.Amount, transaction.Category, transaction.Description, false));
        }
        else
        {
            if (!Withdraw(transaction.Amount))
            {
                throw new InsufficientFundsException(Title, Balance, transaction.Amount);
            }
            _transactions.Add(transaction);
            OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(transaction.Amount, transaction.Category, transaction.Description, true));
        }
    }

    public IReadOnlyList<Transaction> GetHistory() => _transactions.AsReadOnly();
}
