namespace Itmo.ObjectOrientedProgramming.Lab2;

public abstract record CheckStatusResults
{
    private CheckStatusResults() { }

    public sealed record IsNotMarked() : CheckStatusResults;

    public sealed record IsAlreadyMarked() : CheckStatusResults;

    public sealed record FailedCheckingStatus(Message Message) : CheckStatusResults;
}