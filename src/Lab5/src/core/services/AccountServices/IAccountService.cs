using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.AccountServices;

// Эти сервисы - входные порты, манипуляции с данными ядра через них
public interface IAccountService
{
    Task<Account> CreateAccountAsync(Guid adminSessionId, int userId, decimal initialBalance);

    Task<IReadOnlyCollection<Account>?> GetAccountsForCurrentUserAsync(Guid sessionId);

    Task<decimal> GetBalanceAsync(Guid sessionId, Guid accountId);

    Task DepositAsync(Guid sessionId, Guid accountId, decimal amount);

    Task WithdrawAsync(Guid sessionId, Guid accountId, decimal amount);

    Task<IReadOnlyCollection<AccountOperation>?> GetHistoryAsync(Guid sessionId, Guid accountId);

    Task DeleteAccountAsync(Guid adminSessionId, Guid accountId);
}