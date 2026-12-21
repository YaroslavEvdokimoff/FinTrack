using System.Text.Json.Serialization;

namespace FinTrack.Models;

// Настройка полиморфного JSON для сохранения интерфейсов стратегий
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$strategyType")]
[JsonDerivedType(typeof(StandardDebitStrategy), typeDiscriminator: "debit")]
[JsonDerivedType(typeof(CreditWithLimitStrategy), typeDiscriminator: "credit")]
public interface IWithdrawalStrategy
{
    string StrategyName { get; }
    bool TryWithdraw(ref decimal balance, decimal amount);
}

public class StandardDebitStrategy : IWithdrawalStrategy
{
    public string StrategyName => "Дебетовый счет (без овердрафта)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        if (amount <= 0) return false;

        if (balance - amount >= 0)
        {
            balance -= amount;
            return true;
        }

        return false;
    }
}

public class CreditWithLimitStrategy : IWithdrawalStrategy
{
    private const decimal CreditLimit = 50000m;
    private const decimal FeePercent = 0.01m;

    public string StrategyName => "Кредитный счет (Лимит 50 000 ₽, Комиссия 1%)";

    public bool TryWithdraw(ref decimal balance, decimal amount)
    {
        if (amount <= 0) return false;

        decimal remaining = balance - amount;
        decimal fee = remaining < 0 ? amount * FeePercent : 0m;
        decimal finalBalance = remaining - fee;

        if (finalBalance < -CreditLimit)
        {
            return false;
        }

        balance = finalBalance;
        return true;
    }
}
