using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountRepository;

// Этих интерфейсы - выходные порты
public interface IAccountRepository
{
    Task<Account> AddAsync(Account account);

    Task RemoveAsync(Guid accountId);

    Task UpdateAsync(Account account);

    Task<IReadOnlyCollection<Account>?> GetByUserIdAsync(int userId);

    Task<Account?> GetByIdAsync(Guid accountId);
}