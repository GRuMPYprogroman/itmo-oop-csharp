namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;

public class MySession
{
    public MySession(SessionType type, int userId, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        Type = type;
        UserId = userId;
    }

    public Guid Id { get; }

    public int UserId { get; } // у ADMIN нет пользователя

    public SessionType Type { get; init; }

    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public DateTime LastAccessUtc { get; private set; } = DateTime.UtcNow;

    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(10);

    public enum SessionType
    {
        CLIENT,
        ADMIN,
    }

    public bool IsExpired(DateTime nowUtc)
    {
        return LastAccessUtc + Timeout < nowUtc;
    }

    public void Interract()
    {
        LastAccessUtc = DateTime.UtcNow;
    }
}