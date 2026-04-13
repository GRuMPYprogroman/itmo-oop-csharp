using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.AccountServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Controllers;

[ApiController]
[Route("[controller]")]
public class AdminSessionController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly IAccountService _accountService;

    public AdminSessionController(ISessionService sessionService, IAccountService accountService)
    {
        _sessionService = sessionService;
        _accountService = accountService;
    }

    [HttpGet("create")]
    public async Task<ActionResult> CreateAccountAsync(int userId, decimal initialBalance)
    {
        MySession? session = await GetValidSessionOrErrorResult();

        if (session is null)
            return Unauthorized("Admin session required");

        try
        {
            Account account = await _accountService.CreateAccountAsync(session.Id, userId, initialBalance);

            return Ok(account);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("delete")]
    public async Task<ActionResult> DeleteAccountAsync(string accountId)
    {
        MySession? session = await GetValidSessionOrErrorResult();

        if (session is null)
            return Unauthorized("Admin session required");

        if (!Guid.TryParse(accountId, out Guid accountGuid))
            return BadRequest("Invalid accountId");

        try
        {
            await _accountService.DeleteAccountAsync(session.Id, accountGuid);

            return Ok(new { message = "Account deleted" });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized("Only admin can delete accounts");
        }
        catch (NullReferenceException ex)
        {
            return NotFound(ex.Message);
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