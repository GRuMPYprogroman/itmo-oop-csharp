namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;

public class AccountOperation
{
    public int UserId { get; init; }

    public Guid AccountId { get; init; }

    public DateTime OperationDate { get; init; }

    public OperationType Type { get; init; }

    public decimal Amount { get; init; }
}