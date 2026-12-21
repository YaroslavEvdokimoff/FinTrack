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
    public string Currency { get; set; } = "RUB";

    [JsonInclude]
    public decimal Balance { get; private set; }

    [JsonInclude]
    public IWithdrawalStrategy WithdrawalStrategy { get; private set; }

    public event EventHandler<TransactionEventArgs>? OnTransactionProcessed;

    public Account(string title, decimal initialBalance, IWithdrawalStrategy strategy, string currency = "RUB")
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Currency = string.IsNullOrWhiteSpace(currency) ? "RUB" : currency.Trim().ToUpperInvariant();
        Balance = initialBalance;
        WithdrawalStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    [JsonConstructor]
    public Account(Guid id, string title, string currency, decimal balance, IWithdrawalStrategy withdrawalStrategy)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Title = string.IsNullOrWhiteSpace(title) ? "Новый счет" : title;
        Currency = string.IsNullOrWhiteSpace(currency) ? "RUB" : currency.Trim().ToUpperInvariant();
        Balance = balance;
        WithdrawalStrategy = withdrawalStrategy ?? throw new ArgumentNullException(nameof(withdrawalStrategy));
    }

    public void ChangeStrategy(IWithdrawalStrategy newStrategy)
    {
        WithdrawalStrategy = newStrategy ?? throw new ArgumentNullException(nameof(newStrategy));
    }

    public void Deposit(decimal amount, string category = "Пополнение", string description = "Внесение средств")
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть строго больше нуля.", nameof(amount));

        Balance += amount;
        Transactions.Add(new Transaction(TransactionType.Income, amount, category, description));
        OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(amount, category, description, isExpense: false));
    }

    public void ProcessWithdrawal(decimal amount, string category = "Расход", string description = "")
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма списания должна быть строго больше нуля.", nameof(amount));

        decimal tempBalance = Balance;
        if (!WithdrawalStrategy.TryWithdraw(ref tempBalance, amount))
        {
            throw new InsufficientFundsException(Title, Balance, amount);
        }

        Balance = tempBalance;
        Transactions.Add(new Transaction(TransactionType.Expense, amount, category, description));
        OnTransactionProcessed?.Invoke(this, new TransactionEventArgs(amount, category, description, isExpense: true));
    }

    public void AddTransaction(Transaction transaction)
    {
        if (transaction == null)
            throw new ArgumentNullException(nameof(transaction));

        if (transaction.Type == TransactionType.Income)
        {
            Deposit(transaction.Amount, transaction.Category, transaction.Description);
        }
        else
        {
            ProcessWithdrawal(transaction.Amount, transaction.Category, transaction.Description);
        }
    }

    public IReadOnlyList<Transaction> GetHistory() => Transactions.AsReadOnly();
}
