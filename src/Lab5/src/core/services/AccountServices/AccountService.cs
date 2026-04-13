using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountOperations;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.SessionRepository;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.AccountServices;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountsRepository;
    private readonly ISessionRepository _sessionsRepository;
    private readonly IAccountOperationsRepository _operationsRepository;

    public AccountService(
        IAccountRepository accounts,
        ISessionRepository sessions,
        IAccountOperationsRepository operations)
    {
        _accountsRepository = accounts;
        _sessionsRepository = sessions;
        _operationsRepository = operations;
    }

    // Во всех операция, где используется GUID я предполагаю, что каждое ID-шник с GUID уникален
    // и не может повториться(ради упрощения).
    // Тем не менее, ради избежания возможные, хоть и маловероятных коллизий,
    // в методах, где идёт работа с данными пользователя, сначала ищется сессия => извелкаем id пользователя
    // => ищем по id сессии, принадлежащее этому id
    public async Task<Account> CreateAccountAsync(Guid adminSessionId, int userId, decimal initialBalance)
    {
        MySession? session = await _sessionsRepository.GetByIdAsync(adminSessionId);

        if (session is null)
            throw new NullReferenceException();

        if (session.Type != MySession.SessionType.ADMIN)
        {
            throw new UnauthorizedAccessException();
        }

        var account = new Account(initialBalance)
        {
            UserId = userId,
            AccountId = Guid.NewGuid(),
        };

        Account createdAccount = await _accountsRepository.AddAsync(account);

        var operation = new AccountOperation()
        {
            UserId = userId,
            AccountId = createdAccount.AccountId,
            Amount = initialBalance,
            OperationDate = DateTime.Now,
            Type = OperationType.CreateAccount,
        };

        await _operationsRepository.AddAsync(operation);

        return createdAccount;
    }

    public async Task<IReadOnlyCollection<Account>?> GetAccountsForCurrentUserAsync(Guid sessionId)
    {
        MySession? session = await _sessionsRepository.GetByIdAsync(sessionId);

        if (session is null)
            throw new NullReferenceException();

        if (session.Type != MySession.SessionType.CLIENT)
        {
            throw new UnauthorizedAccessException("Only users can see their accounts");
        }

        return await _accountsRepository.GetByUserIdAsync(session.UserId);
    }

    public async Task<decimal> GetBalanceAsync(Guid sessionId, Guid accountId)
    {
        Account account = await GetAccountById(sessionId, accountId);

        var op = new AccountOperation()
        {
            AccountId = account.AccountId,
            Type = OperationType.BalanceCheck,
            Amount = account.Balance,
            OperationDate = DateTime.Now,
            UserId = account.UserId,
        };

        await _operationsRepository.AddAsync(op);

        return account.Balance;
    }

    public async Task DepositAsync(Guid sessionId, Guid accountId, decimal amount)
    {
        Account account = await GetAccountById(sessionId, accountId);

        account.Deposit(amount);

        await _accountsRepository.UpdateAsync(account);

        var op = new AccountOperation()
        {
            AccountId = account.AccountId,
            Type = OperationType.Deposit,
            Amount = amount,
            OperationDate = DateTime.Now,
            UserId = account.UserId,
        };

        await _operationsRepository.AddAsync(op);
    }

    public async Task WithdrawAsync(Guid sessionId, Guid accountId, decimal amount)
    {
        Account account = await GetAccountById(sessionId, accountId);

        account.Withdraw(amount);

        await _accountsRepository.UpdateAsync(account);

        var op = new AccountOperation()
        {
            AccountId = account.AccountId,
            Type = OperationType.Withdraw,
            Amount = amount,
            OperationDate = DateTime.Now,
            UserId = account.UserId,
        };

        await _operationsRepository.AddAsync(op);
    }

    public async Task<IReadOnlyCollection<AccountOperation>?> GetHistoryAsync(Guid sessionId, Guid accountId)
    {
        MySession? session = await _sessionsRepository.GetByIdAsync(sessionId);

        if (session is null)
            throw new NullReferenceException();

        if (session.Type != MySession.SessionType.CLIENT)
        {
            throw new UnauthorizedAccessException();
        }

        return await _operationsRepository.GetByAccountIdAsync(accountId);
    }

    public async Task DeleteAccountAsync(Guid adminSessionId, Guid accountId)
    {
        MySession? session = await _sessionsRepository.GetByIdAsync(adminSessionId);

        if (session is null)
            throw new NullReferenceException();

        if (session.Type != MySession.SessionType.ADMIN)
        {
            throw new UnauthorizedAccessException("Only user admin can delete accounts");
        }

        Account? account = await _accountsRepository.GetByIdAsync(accountId);

        if (account is null)
        {
            throw new NullReferenceException("No account found with the given ID");
        }

        await _accountsRepository.RemoveAsync(accountId);
    }

    private async Task<Account> GetAccountById(Guid sessionId, Guid accountId)
    {
        MySession? session = await _sessionsRepository.GetByIdAsync(sessionId);

        if (session is null)
            throw new NullReferenceException();

        if (session.Type != MySession.SessionType.CLIENT)
        {
            throw new UnauthorizedAccessException("Only user has access to the account");
        }

        IReadOnlyCollection<Account>? accounts = await _accountsRepository.GetByUserIdAsync(session.UserId);

        Account? account = accounts?.FirstOrDefault(acc => acc.AccountId == accountId);

        if (account is null)
        {
            throw new NullReferenceException("No account found with the given ID");
        }

        return account;
    }
}