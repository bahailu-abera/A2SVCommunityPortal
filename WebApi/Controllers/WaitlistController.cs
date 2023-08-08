using Application.Features.Waitlists.Commands;
using Application.Features.Waitlists.Dtos;
using Application.Features.Waitlists.Queries;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/waitlist")]
    public class WaitlistController : BaseApiController
    {
        [HttpGet]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetWaitlists(
            [FromQuery] string searchTerm = "",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10
        )
        {
            return HandleResult(
                await Mediator.Send(
                    new GetAllWaitlistQuery()
                    {
                        SearchTerm = searchTerm,
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                    }
                )
            );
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
            return HandleResult(
                await Mediator.Send(new CreateWaitlistCommand { Waitlist = waitlist })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateWaitlist(UpdateWaitlistDto waitlist)
        {
            return HandleResult(
                await Mediator.Send(new UpdateWaitlistCommand { Waitlist = waitlist })
            );
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteWaitlist(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteWaitlistCommand { Id = id }));
        }
    }
}
