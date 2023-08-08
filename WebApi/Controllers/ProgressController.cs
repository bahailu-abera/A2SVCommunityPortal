using Application.Features.Progresses.Queries;
using Domain.Entities;
using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/progress")]
    [ApiController]
    public class ProgressController : BaseApiController
    {
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _userManager;

        public ProgressController(IMediator mediator, UserManager<AppUser> userManager)
        {
            _mediator = mediator;
            _userManager = userManager;
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult> GetProgress()
        {
            return HandleResult(
                await _mediator.Send(
                    new GetUserProgressQuery()
                    {
                        AppUserId = _userManager.GetUserId(User) ?? string.Empty
                    }
                )
            );
        }
    }
}
