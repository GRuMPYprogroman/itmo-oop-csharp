namespace Itmo.ObjectOrientedProgramming.Lab2;

public abstract record MarkReadResults
{
    public sealed record Success : MarkReadResults;

    public sealed record MessageAlreadyMarked(Message Message) : MarkReadResults;

    public sealed record FailedMarkingMessage(Message Message) : MarkReadResults;
}