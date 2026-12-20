using System;
using FinTrack.Diagnostics;

namespace FinTrack.Models.Decorators;

public class BankCardDecorator : AccountDecorator
{
    public string CardNumber { get; }

    public BankCardDecorator(Account baseAccount, string cardNumber) : base(baseAccount)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            throw new ArgumentException("Номер карты не может быть пустым.", nameof(cardNumber));

        if (!Program.IsValidCardNumber(cardNumber))
        {
            throw new InvalidCardNumberException(cardNumber);
        }

        CardNumber = cardNumber.Replace(" ", "").Replace("-", "");
    }

    public string GetMaskedNumber()
    {
        if (CardNumber.Length < 4)
        {
            return CardNumber;
        }

        return $"**** **** **** {CardNumber[^4..]}";
    }
}
