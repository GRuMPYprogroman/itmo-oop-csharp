namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;

// Счёт
public class Account
{
    public Account(decimal balance)
    {
        Balance = balance;
    }

    public int UserId { get; init; }

    public Guid AccountId { get; init; }

    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));
        if (Balance < amount) throw new InvalidOperationException("Insufficient funds");

        Balance -= amount;
    }
}