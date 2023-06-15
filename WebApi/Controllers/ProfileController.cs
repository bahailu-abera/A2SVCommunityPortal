using System.Security.Claims;
using Application.Features.Profile.CQRS.Commands;
using Application.Features.Profile.CQRS.Handlers;
using Application.Features.Profile.CQRS.Query;
using Application.Features.Profile.DTOs;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/[Controller]")]
[ApiController]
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
    public async Task<ActionResult> GetProfile()
    {
        return HandleResult(await _mediator.Send(new GetUserProfileCommand
        {
            UserId = _userManager.GetUserId(User)
        }));
    }

    [HttpPost("me")]
    [Authorize]
    public async Task<ActionResult> UpdateProfile([FromBody] UpdateUserProfileDto updateUserProfileDto)
    {
        return HandleResult(await _mediator.Send(
            new UpdateUserProfileCommand
            {
                UserId = _userManager.GetUserId(User),
                UpdateUserProfileDto = updateUserProfileDto
            }));
    }

    [HttpGet]
    [Authorize(Roles = "HeadOfEducation")]
    public async Task<ActionResult> GetProfile([FromQuery(Name = "userId")] string userId)
    {
        return HandleResult(await _mediator.Send(new GetUserProfileCommand
        {
            UserId = userId
        }));
    }

    [HttpPost("Applay")]
    // [Authorize]
    public async Task<ActionResult> Applay()
    {
        return HandleResult(await _mediator.Send(
            new ApplayCommand
            {
                UserId = _userManager.GetUserId(User),
            }));
    }

}