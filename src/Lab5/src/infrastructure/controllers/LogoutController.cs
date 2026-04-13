using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Controllers;

[ApiController]
[Route("[controller]")]
public class LogoutController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public LogoutController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public async Task<ActionResult> Logout()
    {
        if (!Request.Cookies.TryGetValue("SessionId", out string? sessionIdString))
            return BadRequest("Already logged out");

        if (!Guid.TryParse(sessionIdString, out Guid sessionId))
            return StatusCode(500, "Session ID is invalid");

        try
        {
            Response.Cookies.Delete("SessionId");

            await _sessionService.RemoveSessionAsync(sessionId);
        }
        catch (Exception)
        {
        }

        return Ok("Session logged out");
    }
}