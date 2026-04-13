namespace Itmo.ObjectOrientedProgramming.Lab1;

public struct Speed
{
    public double Magnitude { get; }

    public Speed(double magnitude)
    {
        if (magnitude < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(magnitude), "Speed magnitude cannot be negative.");
        }

        Magnitude = magnitude;
    }

    public Speed WithMagnitude(double newMagnitude)
        => new Speed(newMagnitude);
}