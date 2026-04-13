namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private readonly IReadOnlyCollection<ISegment> _segments;

    private readonly double _limitSpeed;

    private readonly Train _train;

    public Route(IReadOnlyCollection<ISegment> segments, double limitSpeed, Train train)
    {
        _segments = segments;
        _limitSpeed = limitSpeed;
        _train = train;
    }

    public PassSegmentResult TryPassSegments()
    {
        PassSegmentResult result = new PassSegmentResult.Success();

        foreach (ISegment segment in _segments)
        {
            result = segment.TryPassSegment(_train);

            if (result is not PassSegmentResult.Success) break;
        }

        if (_train.Speed.Magnitude > _limitSpeed) return new PassSegmentResult.TrainSpeedExceedsLimit(_limitSpeed, _train.Speed.Magnitude);

        return result;
    }
}