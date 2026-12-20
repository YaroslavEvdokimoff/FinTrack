using FinTrack.Models;

namespace FinTrack.Models.Decorators;

public abstract class AccountDecorator : Account
{
    protected readonly Account BaseAccount;

    protected AccountDecorator(Account baseAccount)
        : base(baseAccount.Title, baseAccount.Balance, baseAccount.WithdrawalStrategy)
    {
        BaseAccount = baseAccount;
        Id = baseAccount.Id;
    }
}
