using Application.Features.Auth.CQRS.Commands;
using Application.Features.Auth.DTOs;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/[Controller]")]
[ApiController]
public class AuthController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly UserManager<AppUser> _userManager;

    public AuthController(IMediator mediator, UserManager<AppUser> userManager)
    {
        _mediator = mediator;
        _userManager = userManager;
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginUserDto loginDto)
    {
        var command = new LoginUserCommand { LoginUserDto = loginDto };
        return HandleResult(await _mediator.Send(command));
    }

    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] RegisterUserDto registerDto)
    {
        var command = new RegisterUserCommand { RegisterUserDto = registerDto };
        return HandleResult(await _mediator.Send(command));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        var command = new ChangePasswordCommand
            { ChangePasswordDto = changePasswordDto, UserId = _userManager.GetUserId(User)! };
        return HandleResult(await _mediator.Send(command));
    }
}