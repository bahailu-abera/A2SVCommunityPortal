

using Application.Features.Standings.Command;
using Application.Features.Standings.Dto;
using Application.Features.Standings.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    public class StandingController : BaseApiController
    {
        [HttpGet] //api/Standings

        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllStandingsQuery()));
        }

        //    get standing by Id 
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStanding(int id)
        {
            return HandleResult(await Mediator.Send(new GetStandingByIdQuery { Id = id }));
        }
        [HttpGet("user/{userid}")]
        public async Task<IActionResult> GetStandingsByUserId(string userid)
        {
            return HandleResult(await Mediator.Send(new GetStandingsByUserIdQuery { UserId = userid }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateStanding(CreateStandingDto Standing)
        {
            return HandleResult(await Mediator.Send(new CreateStandingCommand { Standing = Standing }));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStanding(UpdateStandingDto Standing)
        {
            return HandleResult(await Mediator.Send(new UpdateStandingCommand { Standing = Standing }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStanding(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteStandingCommand { Id = id }));
        }
    }
}