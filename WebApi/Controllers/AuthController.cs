using Application.Features.Auth.Commands;
using Application.Features.Auth.Dtos;
using Domain.Entities;
using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/auth")]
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
        public async Task<ActionResult> LoginAsync([FromBody] LoginUserDto loginDto)
        {
            var command = new LoginUserCommand { LoginUserDto = loginDto };

            return HandleResult(await _mediator.Send(command));
        }

        [HttpPost("register")]
        public async Task<ActionResult> RegisterAsync([FromBody] RegisterUserDto registerDto)
        {
            var command = new RegisterUserCommand { RegisterUserDto = registerDto };

            return HandleResult(await _mediator.Send(command));
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<ActionResult> ChangePasswordAsync(
            [FromBody] ChangePasswordDto changePasswordDto
        )
        {
            var command = new ChangePasswordCommand
            {
                ChangePasswordDto = changePasswordDto,
                UserId = _userManager.GetUserId(User)!
            };

            return HandleResult(await _mediator.Send(command));
        }
    }
}
