using Application.Features.Divisions.Command;
using Application.Features.Divisions.Dto;
using Application.Features.Divisions.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    public class DivisionsController : BaseApiController
    {
        [HttpGet] //api/Divisions
        public async Task<IActionResult> GetDivision()
        {
            return HandleResult(await Mediator.Send(new GetAllDivisionQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDivision(int id)
        {
            return HandleResult(await Mediator.Send(new GetDivisionByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateDivision(CreateDivisionDto Division)
        {
            return HandleResult(await Mediator.Send(new CreateDivisionCommand { Division = Division }));
        }


        [HttpPut]
        public async Task<IActionResult> UpdateDivision(UpdateDivisionDto Division)
        {
            return HandleResult(await Mediator.Send(new UpdateDivisionCommand { Division = Division }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleleteDivision(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteDivisionCommand { Id = id }));
        }
    }
}
