namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Train
{
    private readonly Mass _mass;

    private readonly double _maxForce;

    private readonly double _accuracy;

    public Speed Speed { get; set; } = new Speed(0);

    public double Acceleration { get; set; } = 0;

    public Train(Mass mass, double maxForce, double accuracy)
    {
        _mass = mass;
        _maxForce = maxForce;
        _accuracy = accuracy;
    }

    public Time CalculateTime(int distance)
    {
        if (distance <= 0) return new Time() { Magnitude = 0 };

        double time = 0;
        double remainingDistance = distance;

        while (remainingDistance > 0)
        {
            double newSpeed = Speed.Magnitude + (Acceleration * _accuracy);

            if (newSpeed <= 0 && Acceleration <= 0) return new Time() { Magnitude = 0 };

            double step = newSpeed * _accuracy;

            if (step <= 0)
                return new Time() { Magnitude = 0 };

            remainingDistance -= step;
            Speed = Speed.WithMagnitude(newSpeed);
            time += _accuracy;
        }

        return new Time() { Magnitude = time };
    }

    public PassSegmentResult TryApplyForce(double force)
    {
        if (force > _maxForce) return new PassSegmentResult.AppliedForceExceedsLimit(_maxForce, force);

        if (Math.Abs(force) > 0)
            Acceleration = force / _mass.Magnitude;

        return new PassSegmentResult.Success();
    }
}