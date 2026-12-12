namespace FinTrack.Models;

public class DebitAccount : Account
{
    public DebitAccount(string title, decimal initialBalance = 0m) : base(title, initialBalance) { }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0) return false;

        if (Balance - amount < 0)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }
}
