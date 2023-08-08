using Application.Features.Divisions.Commands;
using Application.Features.Divisions.Dtos;
using Application.Features.Divisions.Queries;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/divisions")]
    public class DivisionsController : BaseApiController
    {
        [HttpGet]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetDivision()
        {
            return HandleResult(await Mediator.Send(new GetAllDivisionQuery()));
        }

        [HttpGet("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetDivision(int id)
        {
            return HandleResult(await Mediator.Send(new GetDivisionByIdQuery { Id = id }));
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateDivision(CreateDivisionDto division)
        {
            return HandleResult(
                await Mediator.Send(new CreateDivisionCommand { Division = division })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateDivision(UpdateDivisionDto division)
        {
            return HandleResult(
                await Mediator.Send(new UpdateDivisionCommand { Division = division })
            );
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleleteDivision(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteDivisionCommand { Id = id }));
        }
    }
}
