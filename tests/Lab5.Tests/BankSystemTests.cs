using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountOperations;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.AccountRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.SessionRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.AccountServices;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class BankSystemTests
{
    private readonly IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
    private readonly ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();
    private readonly IAccountOperationsRepository operationsRepository = Substitute.For<IAccountOperationsRepository>();

    [Fact]
    public async Task TryWithdrawAsync_ShouldSaveUpdatedAccount_WhenBalanceIsSufficient()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        const int userId = 1;
        const decimal initialBalance = 100;
        const decimal withdrawAmount = 40;

        var account = new Account(initialBalance)
        {
            UserId = userId,
            AccountId = accountId,
        };

        var session = new MySession(MySession.SessionType.CLIENT, userId);

        sessionRepository
            .GetByIdAsync(sessionId)
            .Returns(Task.FromResult<MySession?>(session));

        accountRepository
            .GetByUserIdAsync(userId)
            .Returns(Task.FromResult<IReadOnlyCollection<Account>?>(new[] { account }));

        var service = new AccountService(accountRepository, sessionRepository, operationsRepository);

        // Act
        await service.WithdrawAsync(sessionId, accountId, withdrawAmount);

        // Assert
        await accountRepository.Received(1).UpdateAsync(
            Arg.Is<Account>(a =>
                a.AccountId == accountId &&
                a.UserId == userId &&
                a.Balance == initialBalance - withdrawAmount));

        await operationsRepository.Received(1).AddAsync(
            Arg.Is<AccountOperation>(op =>
                op.AccountId == accountId &&
                op.Amount == withdrawAmount &&
                op.Type == OperationType.Withdraw));
    }

    [Fact]
    public async Task TryWithdrawAsync_ShouldThrowException_WhenBalanceIsInsufficient()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        const int userId = 1;
        const decimal initialBalance = 50;
        const decimal withdrawAmount = 100;

        var account = new Account(initialBalance)
        {
            UserId = userId,
            AccountId = accountId,
        };

        var session = new MySession(MySession.SessionType.CLIENT, userId);

        sessionRepository
            .GetByIdAsync(sessionId)
            .Returns(Task.FromResult<MySession?>(session));

        accountRepository
            .GetByUserIdAsync(userId)
            .Returns(Task.FromResult<IReadOnlyCollection<Account>?>(new[] { account }));

        var service = new AccountService(accountRepository, sessionRepository, operationsRepository);

        // Act
        async Task Act() => await service.WithdrawAsync(sessionId, accountId, withdrawAmount);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(Act);

        await accountRepository.DidNotReceive().UpdateAsync(Arg.Any<Account>());
        await operationsRepository.DidNotReceive().AddAsync(Arg.Any<AccountOperation>());
    }

    [Fact]
    public async Task TryDepositAsync_ShouldSaveUpdatedAccountWithNewBalance_WhenSessionIsCorrect()
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        const int userId = 1;
        const decimal initialBalance = 100;
        const decimal depositAmount = 25;

        var account = new Account(initialBalance)
        {
            UserId = userId,
            AccountId = accountId,
        };

        var session = new MySession(MySession.SessionType.CLIENT, userId);

        sessionRepository
            .GetByIdAsync(sessionId)
            .Returns(Task.FromResult<MySession?>(session));

        accountRepository
            .GetByUserIdAsync(userId)
            .Returns(Task.FromResult<IReadOnlyCollection<Account>?>(new[] { account }));

        var service = new AccountService(accountRepository, sessionRepository, operationsRepository);

        // Act
        await service.DepositAsync(sessionId, accountId, depositAmount);

        // Assert
        await accountRepository.Received(1).UpdateAsync(
            Arg.Is<Account>(a =>
                a.AccountId == accountId &&
                a.UserId == userId &&
                a.Balance == initialBalance + depositAmount));

        await operationsRepository.Received(1).AddAsync(
            Arg.Is<AccountOperation>(op =>
                op.AccountId == accountId &&
                op.Amount == depositAmount &&
                op.Type == OperationType.Deposit));
    }
}