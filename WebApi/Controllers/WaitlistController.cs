using Application.Features.Waitlist.Command;
using Application.Features.Waitlist.Dto;
using Application.Features.Waitlist.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    public class WaitlistController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllWaitlist()
        {
            return HandleResult(await Mediator.Send(new GetAllWaitlistQuery()));
        }

        [HttpGet("pending-users")]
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
        public async Task<IActionResult> GetWaitlist(long id)
        {
            return HandleResult(await Mediator.Send(new GetWaitlistByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateWaitlist(CreateWaitlistDto createWaitlistDto)
        {
            return HandleResult(await Mediator.Send(new CreateWaitlistCommand { Waitlist = createWaitlistDto }));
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