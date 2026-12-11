using System;

namespace FinTrack.Models;

public enum TransactionType
{
    Income,
    Expense
}

public record Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Date { get; init; } = DateTime.Now;
    public TransactionType Type { get; set; }
    public string Category { get; set; } = "Разное";
    public string Description { get; set; } = string.Empty;

    private decimal _amount;
    public decimal Amount
    {
        get => _amount;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Сумма транзакции должна быть строго больше нуля.", nameof(Amount));
            }
            _amount = value;
        }
    }

    public Transaction(TransactionType type, decimal amount, string category, string description)
    {
        Type = type;
        Amount = amount;
        Category = string.IsNullOrWhiteSpace(category) ? "Разное" : category;
        Description = string.IsNullOrWhiteSpace(description) ? "—" : description;
    }
}
