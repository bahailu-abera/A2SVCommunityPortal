using Application.Features.Divisions.Command;
using Application.Features.Divisions.Dto;
using Application.Features.Divisions.Query;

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
        public async Task<IActionResult> CreateDivision(CreateDivisionDto Division)
        {
            return HandleResult(
                await Mediator.Send(new CreateDivisionCommand { Division = Division })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateDivision(UpdateDivisionDto Division)
        {
            return HandleResult(
                await Mediator.Send(new UpdateDivisionCommand { Division = Division })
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
