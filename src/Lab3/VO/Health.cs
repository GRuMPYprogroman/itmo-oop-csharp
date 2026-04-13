namespace Itmo.ObjectOrientedProgramming.Lab3.VO;

public readonly struct Health
{
    public int Value { get; }

    public Health(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }

    public static Health operator +(Health left, Health right) => new(checked(left.Value + right.Value));

    public static Health operator -(Health left, Health right) => new(Math.Max(0, left.Value - right.Value));
}