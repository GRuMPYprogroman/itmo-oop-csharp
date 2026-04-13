namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public abstract record MessageProcessingResult
{
    private MessageProcessingResult() { }

    public sealed record Accepted : MessageProcessingResult;

    public sealed record Rejected(RejectReason Reason) : MessageProcessingResult;

    public enum RejectReason
    {
        LevelTooLow,
    }
}