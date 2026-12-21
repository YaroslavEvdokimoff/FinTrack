using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FinTrack.Diagnostics;
using FinTrack.Events;
using FinTrack.Storage;

namespace FinTrack.Models;

public class Account : IEntity
{
    [JsonInclude]
    public List<Transaction> Transactions { get; private set; } = new();

    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; }

    [JsonInclude]
    public decimal Balance { get; private set; }

    [JsonInclude]
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public event EventHandler<TransactionEventArgs>? OnTransactionProcessed;

    [JsonConstructor]
    public Account(string title, decimal balance, IWithdrawalStrategy withdrawalStrategy)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Balance = balance;
        WithdrawalStrategy = withdrawalStrategy ?? throw new ArgumentNullException(nameof(withdrawalStrategy));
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
            Transactions.Add(transaction);
            OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(transaction.Amount, transaction.Category, transaction.Description, false));
        }
        else
        {
            if (!Withdraw(transaction.Amount))
            {
                throw new InsufficientFundsException(Title, Balance, transaction.Amount);
            }
            Transactions.Add(transaction);
            OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(transaction.Amount, transaction.Category, transaction.Description, true));
        }
    }

    public IReadOnlyList<Transaction> GetHistory() => Transactions.AsReadOnly();
}
