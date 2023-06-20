using Application.Features.Waitlist.Command;
using Application.Features.Waitlist.Dto;
using Application.Features.Waitlist.Query;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class WaitlistController : BaseApiController
    {
        [HttpGet] //api/Waitlist
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllWaitlistQuery()));
        }

        [HttpGet("pending-users")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetPendingUsers([FromQuery] string searchTerm, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetAllUsersInPendingStateQuery
            {
                SearchTerm = searchTerm,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return HandleResult(await Mediator.Send(query));
        }

        [HttpGet("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetWaitlist(int id)
        {
            return HandleResult(await Mediator.Send(new GetWaitlistByIdQuery { Id = id }));
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateWaitlist(CreateWaitlistDto waitlist)
        {
            return HandleResult(await Mediator.Send(new CreateWaitlistCommand { Waitlist = waitlist }));
        }


        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateWaitlist(UpdateWaitlistDto waitlist)
        {
            return HandleResult(await Mediator.Send(new UpdateWaitlistCommand { Waitlist = waitlist }));
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteWaitlist(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteWaitlistCommand { Id = id }));
        }
    }
}
