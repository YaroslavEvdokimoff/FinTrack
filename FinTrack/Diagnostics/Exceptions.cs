using System;

namespace FinTrack.Diagnostics;

// Исключение при нехватке средств (используется в стратегиях списания)
public class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal AttemptedAmount { get; }

    public InsufficientFundsException(string accountTitle, decimal balance, decimal amount)
        : base($"Невозможно списать {amount:N2} ₽ со счета '{accountTitle}'. Доступно всего: {balance:N2} ₽.")
    {
        CurrentBalance = balance;
        AttemptedAmount = amount;
    }
}

// Исключение при провале проверки по алгоритму Луна (используется в декораторе карт)
public class InvalidCardNumberException : Exception
{
    public string InvalidNumber { get; }

    public InvalidCardNumberException(string invalidNumber)
        : base($"Номер карты '{invalidNumber}' не прошел валидацию контрольной суммы по алгоритму Луна.")
    {
        InvalidNumber = invalidNumber;
    }
}
