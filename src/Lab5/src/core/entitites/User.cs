namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;

public class User
{
    public int Id { get; init; }

    public required string UserName { get; init; }

    public int Pincode { get; init; }
}