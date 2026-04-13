namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record ConnectionResult
{
    private ConnectionResult() { }

    public sealed record Success(string Message) : ConnectionResult;

    public sealed record Fail(string Message) : ConnectionResult;
}