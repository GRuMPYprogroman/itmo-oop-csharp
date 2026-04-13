using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.SessionRepository;

namespace Itmo.ObjectOrientedProgramming.Lab5;

// Просто раз в десять минут удаляет устаревшие сессии
// Необходим, чтобы не хранить кучу неактивных сессий в базе данных
public class TimeHostedService : IHostedService, IDisposable
{
    private readonly IServiceScopeFactory _scopeFactory;
    private Timer? _timer = null;

    public TimeHostedService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }

    private async void DoWork(object? state)
    {
        try
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            ISessionRepository repo = scope.ServiceProvider.GetRequiredService<ISessionRepository>();

            await repo.RemoveExpiredAsync(DateTime.UtcNow);
        }
        catch (Exception)
        {
        }
    }
}