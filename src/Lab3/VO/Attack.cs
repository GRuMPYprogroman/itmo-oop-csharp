namespace Itmo.ObjectOrientedProgramming.Lab3.VO;

public readonly struct Attack
{
    public int Value { get; }

    public Attack(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }

    public static Attack operator +(Attack left, Attack right) => new(checked(left.Value + right.Value));

    public static Attack operator -(Attack left, Attack right) => new(Math.Max(0, left.Value - right.Value));
}