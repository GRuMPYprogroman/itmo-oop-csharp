using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.AccountServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientSessionController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly IAccountService _accountService;

    public ClientSessionController(ISessionService sessionService, IAccountService accountService)
    {
        _sessionService = sessionService;
        _accountService = accountService;
    }

    [HttpGet("Balance")]
    public async Task<ActionResult<UserAccountDto>> GetBalanceAsync(string accountId)
    {
        try
        {
            MySession? session = await GetValidSessionOrErrorResult();

            if (!Guid.TryParse(accountId, out Guid accountGuid))
                return BadRequest(new { message = "Invalid account id" });

            if (session is null)
                return Unauthorized(new { message = "Invalid or expired session" });

            decimal balance = await _accountService.GetBalanceAsync(session.Id, accountGuid);

            var response = new UserAccountDto(accountGuid, balance);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("Withdraw")]
    public async Task<ActionResult<UserAccountDto>> WithdrawAsync(string accountId, decimal amount)
    {
        try
        {
            MySession? session = await GetValidSessionOrErrorResult();

            if (session is null)
                return Unauthorized(new { message = "Invalid or expired session" });

            if (!Guid.TryParse(accountId, out Guid accountGuid))
                return BadRequest(new { message = "Invalid account id" });

            await _accountService.WithdrawAsync(session.Id, accountGuid, amount);

            decimal balance = await _accountService.GetBalanceAsync(session.Id, accountGuid);

            return Ok(new UserAccountDto(accountGuid, balance));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("Deposit")]
    public async Task<ActionResult<UserAccountDto>> DepositAsync(string accountId, decimal amount)
    {
        try
        {
            MySession? session = await GetValidSessionOrErrorResult();

            if (session is null)
                return Unauthorized(new { message = "Invalid or expired session" });

            if (!Guid.TryParse(accountId, out Guid accountGuid))
                return BadRequest(new { message = "Invalid account id" });

            await _accountService.DepositAsync(session.Id, accountGuid, amount);

            decimal balance = await _accountService.GetBalanceAsync(session.Id, accountGuid);

            return Ok(new UserAccountDto(accountGuid, balance));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("History")]
    public async Task<ActionResult> GetAccountHistoryAsync(string accountId)
    {
        try
        {
            MySession? session = await GetValidSessionOrErrorResult();

            if (session is null)
                return Unauthorized(new { message = "Invalid or expired session" });

            if (!Guid.TryParse(accountId, out Guid accountGuid))
                return BadRequest(new { message = "Invalid account id" });

            IReadOnlyCollection<AccountOperation>? history = await _accountService.GetHistoryAsync(session.Id, accountGuid);

            return Ok(history);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("Accounts")]
    public async Task<ActionResult> GetAllAccounts()
    {
        try
        {
            MySession? session = await GetValidSessionOrErrorResult();

            if (session is null)
                return Unauthorized(new { message = "Invalid or expired session" });

            IReadOnlyCollection<Account>? accounts = await _accountService.GetAccountsForCurrentUserAsync(session.Id);

            return Ok(accounts);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private async Task<MySession?> GetValidSessionOrErrorResult()
    {
        if (!Request.Cookies.TryGetValue("SessionId", out string? sessionIdString))
            return null;

        if (!Guid.TryParse(sessionIdString, out Guid sessionId))
            return null;

        try
        {
            return await _sessionService.GetByIdAsync(sessionId);
        }
        catch
        {
            return null;
        }
    }
}