using System;

namespace FinTrack.Models.Decorators;

public class BankCardDecorator : AccountDecorator
{
    public string CardNumber { get; }

    public BankCardDecorator(Account baseAccount, string cardNumber) : base(baseAccount)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            throw new ArgumentException("Номер карты не может быть пустым.", nameof(cardNumber));

        if (Program.IsValidCardNumber(cardNumber))
        {
            CardNumber = cardNumber.Replace(" ", "").Replace("-", "");
        }
        else
        {
            CardNumber = "INVALID-CARD";
        }
    }

    public string GetMaskedNumber()
    {
        if (CardNumber == "INVALID-CARD" || CardNumber.Length < 4)
        {
            return CardNumber;
        }

        return $"**** **** **** {CardNumber[^4..]}";
    }
}
