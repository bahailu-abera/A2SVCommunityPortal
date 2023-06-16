using Application.Features.Contests.Command;
using Application.Features.Contests.Dto;
using Application.Features.Contests.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class ContestsController : BaseApiController
    {
        [HttpGet] //api/Contests
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllContestQuery()));
        }

        [HttpGet("ContestsWithStandings")] //api/ContestsWithStandings
        public async Task<IActionResult> GetContestsWithStandings()
        {
            return HandleResult(await Mediator.Send(new GetAllContestWithStandingsQuery()));
        }

        [HttpGet]
        [Route("recent")]
        public async Task<IActionResult> GetRecentContests()
        {
            return HandleResult(await Mediator.Send(new GetAllRecentContestQuery()));
        }

        [HttpGet]
        [Route("upcoming")]
        public async Task<IActionResult> GetUpcomingContests()
        {
            return HandleResult(await Mediator.Send(new GetAllUpcomingContestQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContest(int id)
        {
            return HandleResult(await Mediator.Send(new GetContestByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateContest(CreateContestDto Contest)
        {
            return HandleResult(await Mediator.Send(new CreateContestCommand { Contest = Contest }));
        }


        [HttpPut]
        public async Task<IActionResult> UpdateContest(UpdateContestDto Contest)
        {
            return HandleResult(await Mediator.Send(new UpdateContestCommand { Contest = Contest }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContest(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteContestCommand { Id = id }));
        }
    }
}
