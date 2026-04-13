namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Station : ISegment
{
    private readonly double _limitSpeed;

    private readonly double _force;

    private readonly double _congestion;

    private readonly double _duration;

    public Station(double limitSpeed, double force, double congestion, double duration)
    {
        _limitSpeed = limitSpeed;
        _force = force;
        _congestion = congestion;
        _duration = duration;
    }

    public PassSegmentResult TryPassSegment(Train train)
    {
        if (train.Speed.Magnitude > _limitSpeed)
            return new PassSegmentResult.TrainSpeedExceedsLimit(_limitSpeed, train.Speed.Magnitude);

        double trainSpeed = train.Speed.Magnitude;

        train.Speed = train.Speed.WithMagnitude(0);
        train.Acceleration = 0;

        var waitTime = new Time() { Magnitude = _duration + (2 * _congestion) };

        PassSegmentResult result = train.TryApplyForce(_force);

        if (result is PassSegmentResult.Success)
        {
            train.Speed = train.Speed.WithMagnitude(trainSpeed);
            return new PassSegmentResult.Success();
        }

        return result;
    }
}