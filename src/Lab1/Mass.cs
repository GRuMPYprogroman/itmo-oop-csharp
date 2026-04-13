namespace Itmo.ObjectOrientedProgramming.Lab1;

public struct Mass
{
    private readonly double magnitude;

    public required double Magnitude
    {
        get => magnitude;
        init
        {
            if (magnitude < 0) throw new Exception("Mass magnitude should be non-negative");
            magnitude = value;
        }
    }
}