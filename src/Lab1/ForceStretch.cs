namespace Itmo.ObjectOrientedProgramming.Lab1;

public class ForceStretch : ISegment
{
    private readonly int _duration;

    private readonly double _force;

    public ForceStretch(int duration, double force)
    {
        _duration = duration;
        _force = force;
    }

    public PassSegmentResult TryPassSegment(Train train)
    {
        PassSegmentResult result = new PassSegmentResult.Success();

        result = train.TryApplyForce(_force);

        if (result is PassSegmentResult.Success)
        {
            Time time = train.CalculateTime(_duration);
            if (time.Magnitude == 0) result = new PassSegmentResult.FailedCalculatingTime();
        }

        return result;
    }
}