using System;

namespace FinTrack.Events;

public class TransactionEventArgs : EventArgs
{
    public decimal Amount { get; }
    public string Description { get; }
    public string Category { get; }
    public bool IsExpense { get; }

    public TransactionEventArgs(decimal amount, string category, string description, bool isExpense)
    {
        Amount = amount;
        Category = category;
        Description = description;
        IsExpense = isExpense;
    }
}
