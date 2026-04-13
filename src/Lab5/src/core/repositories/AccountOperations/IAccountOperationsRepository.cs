using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountOperations;

public interface IAccountOperationsRepository
{
    Task<AccountOperation> AddAsync(AccountOperation operation);

    Task<IReadOnlyCollection<AccountOperation>?> GetByAccountIdAsync(Guid accountId);
}