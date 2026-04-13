using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.UserServices;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Infrastructure.Controllers;

[ApiController]
[Route("[controller]")]
public class RegistrationController : ControllerBase
{
    private readonly IUserService _userService;

    public RegistrationController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("User")]
    public async Task<ActionResult<RegistrationResponseDto>> CreateUser(string username, int pincode)
    {
        try
        {
            User createdUser = await _userService.CreateAsync(username, pincode);

            var response = new RegistrationResponseDto(createdUser.Id, createdUser.UserName);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}