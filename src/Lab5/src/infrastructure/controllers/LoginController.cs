using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.SessionServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Controllers;

// Контроллеры - Input Adapters
[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public LoginController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet("user-login")]
    public async Task<ActionResult<SessionResponseDto>> UserLogin(int userId, int pincode)
    {
        try
        {
            MySession session = await _sessionService.CreateClientSessionAsync(userId, pincode);

            var response = new SessionResponseDto(session.Id, session.Type.ToString());

            Response.Cookies.Append("SessionId", session.Id.ToString(), new CookieOptions()
            {
                Expires = DateTimeOffset.UtcNow.AddMinutes(10),
                Path = "/",
            });

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("admin-login")]
    public async Task<ActionResult<SessionResponseDto>> AdminLogin(string systemPassword)
    {
        try
        {
            MySession session = await _sessionService.CreateAdminSessionAsync(systemPassword);

            var response = new SessionResponseDto(session.Id, session.Type.ToString());

            Response.Cookies.Append("SessionId", session.Id.ToString(), new CookieOptions()
            {
                Expires = DateTimeOffset.UtcNow.AddMinutes(10),
                Path = "/",
            });

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("current-session")]
    public async Task<ActionResult<SessionResponseDto>> CurrentSession(string sessionId)
    {
        if (!Guid.TryParse(sessionId, out Guid sessionGuid))
            return StatusCode(500, "Session ID is invalid");

        MySession? session = await _sessionService.GetByIdAsync(sessionGuid);

        if (session is null)
            return NotFound("Session with such id doesn't exist");

        var response = new SessionResponseDto(session.Id, session.Type.ToString());

        return Ok(response);
    }
}