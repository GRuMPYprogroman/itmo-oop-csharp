namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record CommandResult
{
    private CommandResult() { }

    public sealed record Success(string? Message = null) : CommandResult;

    public sealed record Fail(string Message) : CommandResult;
}