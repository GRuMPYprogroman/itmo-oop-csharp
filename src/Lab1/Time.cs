namespace Itmo.ObjectOrientedProgramming.Lab1;

public struct Time
{
    private readonly double magnitude;

    public required double Magnitude
    {
        get => magnitude;
        init
        {
            if (magnitude < 0) throw new Exception("Time can't be negative");
            magnitude = value;
        }
    }
}