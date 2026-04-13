namespace Itmo.ObjectOrientedProgramming.Lab1;

public class SimpleStretch : ISegment
{
    private readonly int _duration;

    public SimpleStretch(int duration)
    {
        _duration = duration;
    }

    public PassSegmentResult TryPassSegment(Train train)
    {
        Time time = train.CalculateTime(_duration);
        if (time.Magnitude == 0) return new PassSegmentResult.FailedCalculatingTime();

        return new PassSegmentResult.Success();
    }
}