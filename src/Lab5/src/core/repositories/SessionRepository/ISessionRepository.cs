using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.SessionRepository;

public interface ISessionRepository
{
    Task<MySession?> GetByIdAsync(Guid sessionId);

    Task<MySession> AddAsync(MySession session);

    Task UpdateAsync(MySession session);

    Task RemoveAsync(Guid sessionId);

    Task RemoveExpiredAsync(DateTime nowUtc);
}