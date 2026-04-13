namespace Itmo.ObjectOrientedProgramming.Lab1;

public abstract record PassSegmentResult
{
    private PassSegmentResult() { }

    public sealed record Success : PassSegmentResult;

    public sealed record TrainSpeedExceedsLimit(double MaxSpeed, double TrainSpeed) : PassSegmentResult;

    public sealed record AppliedForceExceedsLimit(double MaxForce, double Force) : PassSegmentResult;

    public sealed record FailedCalculatingTime() : PassSegmentResult;
}