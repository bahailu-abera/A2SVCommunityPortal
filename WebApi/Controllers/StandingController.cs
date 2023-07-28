using Application.Features.Standings.Command;
using Application.Features.Standings.Dto;
using Application.Features.Standings.Query;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/standings")]
    public class StandingController : BaseApiController
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllStandingsQuery()));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetStanding(int id)
        {
            return HandleResult(await Mediator.Send(new GetStandingByIdQuery { Id = id }));
        }

        [HttpGet("user/{userid}")]
        [Authorize]
        public async Task<IActionResult> GetStandingsByUserId(string userid)
        {
            return HandleResult(
                await Mediator.Send(new GetStandingsByUserIdQuery { UserId = userid })
            );
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateStanding(CreateStandingDto Standing)
        {
            return HandleResult(
                await Mediator.Send(new CreateStandingCommand { Standing = Standing })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateStanding(UpdateStandingDto Standing)
        {
            return HandleResult(
                await Mediator.Send(new UpdateStandingCommand { Standing = Standing })
            );
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteStanding(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteStandingCommand { Id = id }));
        }
    }
}
