using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.SessionRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.UserRepository;
using Microsoft.Extensions.Options;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IUserRepository _userRepository;
    private readonly AuthenticationOptions _authOptions;

    public SessionService(ISessionRepository sessions, IUserRepository users, IOptions<AuthenticationOptions> options)
    {
        _sessionRepository = sessions;
        _userRepository = users;
        _authOptions = options.Value;
    }

    public async Task<MySession> CreateClientSessionAsync(int userId, int pincode)
    {
        User? user = await _userRepository.GetByIdAsync(userId);

        if (user is null)
        {
            throw new NullReferenceException("User not found");
        }

        if (user.Pincode != pincode)
        {
            throw new UnauthorizedAccessException("Pincode doesn't match");
        }

        var session = new MySession(MySession.SessionType.CLIENT, userId);

        return await _sessionRepository.AddAsync(session);
    }

    public async Task<MySession> CreateAdminSessionAsync(string systemPassword)
    {
        if (_authOptions.AdminPassword != systemPassword)
        {
            throw new UnauthorizedAccessException("Invalid admin password");
        }

        var session = new MySession(MySession.SessionType.ADMIN, _authOptions.AdminId);

        return await _sessionRepository.AddAsync(session);
    }

    public async Task<MySession?> GetByIdAsync(Guid sessionId)
    {
        MySession? session = await _sessionRepository.GetByIdAsync(sessionId);

        if (session is not null)
        {
            if (session.IsExpired(DateTime.UtcNow))
            {
                await _sessionRepository.RemoveAsync(sessionId);

                throw new UnauthorizedAccessException("Session expired");
            }

            session.Interract();

            await _sessionRepository.UpdateAsync(session);
        }

        return session;
    }

    public async Task RemoveSessionAsync(Guid sessionId)
    {
        await _sessionRepository.RemoveAsync(sessionId);
    }
}