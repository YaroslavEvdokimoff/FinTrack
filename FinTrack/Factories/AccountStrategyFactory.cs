using System;
using FinTrack.Models;

namespace FinTrack.Factories;

public static class AccountStrategyFactory
{
    public static IWithdrawalStrategy CreateStrategy(string choice) => choice switch
    {
        "1" => new StandardDebitStrategy(),
        "2" => new CreditWithLimitStrategy(),
        _ => throw new ArgumentException("Неизвестный тип стратегии. Выберите 1 или 2.", nameof(choice))
    };
}
