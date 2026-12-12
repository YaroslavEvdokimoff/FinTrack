namespace FinTrack.Models;

public class CreditAccount : Account
{
    private const decimal CreditLimit = 50000m;
    private const decimal FeePercent = 0.01m;

    public CreditAccount(string title, decimal initialBalance = 0m) : base(title, initialBalance) { }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;

        decimal remaining = Balance - amount;
        decimal fee = remaining < 0 ? amount * FeePercent : 0m;

        if (remaining - fee < -CreditLimit)
        {
            return false;
        }

        Balance = remaining - fee;
        return true;
    }
}
