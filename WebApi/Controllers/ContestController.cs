using Application.Features.Contests.Commands;
using Application.Features.Contests.Dtos;
using Application.Features.Contests.Queries;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/contests")]
    public class ContestController : BaseApiController
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetContests()
        {
            return HandleResult(await Mediator.Send(new GetAllContestQuery()));
        }

        [HttpGet("contests-with-standing")]
        [Authorize]
        public async Task<IActionResult> GetContestsWithStandings()
        {
            return HandleResult(await Mediator.Send(new GetAllContestWithStandingQuery()));
        }

        [HttpGet("recent")]
        [Authorize]
        public async Task<IActionResult> GetRecentContests()
        {
            return HandleResult(await Mediator.Send(new GetAllRecentContestQuery()));
        }

        [HttpGet("upcoming")]
        [Authorize]
        public async Task<IActionResult> GetUpcomingContests()
        {
            return HandleResult(await Mediator.Send(new GetAllUpcomingContestQuery()));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetContest(int id)
        {
            return HandleResult(await Mediator.Send(new GetContestByIdQuery { Id = id }));
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateContest(CreateContestDto contest)
        {
            return HandleResult(
                await Mediator.Send(new CreateContestCommand { Contest = contest })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateContest(UpdateContestDto contest)
        {
            return HandleResult(
                await Mediator.Send(new UpdateContestCommand { Contest = contest })
            );
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteContest(long id)
        {
            return HandleResult(await Mediator.Send(new DeleteContestCommand { Id = id }));
        }

        [HttpGet("contest-stat")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetGroupStats()
        {
            return HandleResult(await Mediator.Send(new GetContestStatQuery { }));
        }

        [Authorize("AdminOnly")]
        [HttpPost("fill/{id}")]
        public async Task<IActionResult> FillContestData(int id)
        {
            return HandleResult(await Mediator.Send(new FillContestDataCommand() { Id = id }));
        }
    }
}
