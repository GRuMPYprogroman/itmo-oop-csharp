using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;

public interface ISessionService
{
    Task<MySession> CreateClientSessionAsync(int userId, int pincode);

    Task<MySession> CreateAdminSessionAsync(string systemPassword);

    Task<MySession?> GetByIdAsync(Guid sessionId);

    Task RemoveSessionAsync(Guid sessionId);
}