using Application.Features.Waitlist.Command;
using Application.Features.Waitlist.Dto;
using Application.Features.Waitlist.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class WaitlistController : BaseApiController
    {
        [HttpGet] //api/Waitlist
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllWaitlistQuery()));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetWaitlist(int id)
        {
            return HandleResult(await Mediator.Send(new GetWaitlistByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateWaitlist(CreateWaitlistDto waitlist)
        {
            return HandleResult(await Mediator.Send(new CreateWaitlistCommand { Waitlist = waitlist }));
        }


        [HttpPut]
        public async Task<IActionResult> UpdateWaitlist(UpdateWaitlistDto waitlist)
        {
            return HandleResult(await Mediator.Send(new UpdateWaitlistCommand { Waitlist = waitlist }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWaitlist(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteWaitlistCommand { Id = id }));
        }
    }
}