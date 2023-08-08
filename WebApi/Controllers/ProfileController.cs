using Application.Features.Profiles.Commands;
using Application.Features.Profiles.Dtos;
using Application.Features.Profiles.Queries;
using Domain.Entities;
using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/profiles")]
    public class ProfileController : BaseApiController
    {
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _userManager;

        public ProfileController(IMediator mediator, UserManager<AppUser> userManager)
        {
            _mediator = mediator;
            _userManager = userManager;
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult> GetProfileAsync()
        {
            return HandleResult(
                await _mediator.Send(
                    new GetUserProfileCommand { UserId = _userManager.GetUserId(User) }
                )
            );
        }

        [HttpGet]
        [Authorize("AdminOnly")]
        public async Task<ActionResult> GetProfileAsync([FromQuery(Name = "userId")] string userId)
        {
            return HandleResult(
                await _mediator.Send(new GetUserProfileCommand { UserId = userId })
            );
        }

        [HttpPost("me")]
        [Authorize]
        public async Task<ActionResult> UpdateProfileAsync(
            [FromForm] UpdateUserProfileDto updateUserProfileDto
        )
        {
            return HandleResult(
                await _mediator.Send(
                    new UpdateUserProfileCommand
                    {
                        UserId = _userManager.GetUserId(User),
                        UpdateUserProfileDto = updateUserProfileDto
                    }
                )
            );
        }

        [HttpPost("apply")]
        [Authorize]
        public async Task<ActionResult> ApplayAsync()
        {
            return HandleResult(
                await _mediator.Send(new ApplyCommand { UserId = _userManager.GetUserId(User), })
            );
        }
    }
}
