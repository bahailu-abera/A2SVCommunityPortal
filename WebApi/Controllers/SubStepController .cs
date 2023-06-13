using Application.Features.SubSteps.Command;
using Application.Features.SubSteps.Dto;
using Application.Features.SubSteps.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class SubStepsController : BaseApiController
    {
        [HttpGet] //api/SubSteps
        public async Task<IActionResult> GetSubSteps()
        {
            return HandleResult(await Mediator.Send(new GetAllSubStepQuery()));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubStep(int id)
        {
            return HandleResult(await Mediator.Send(new GetSubStepByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubStep(CreateSubStepDto SubStep)
        {
            return HandleResult(await Mediator.Send(new CreateSubStepCommand{ SubStep  = SubStep }));
        }


        [HttpPut]
        public async Task<IActionResult> UpdateSubStep(UpdateSubStepDto SubStep)
        {
            return HandleResult(await Mediator.Send(new UpdateSubStepCommand { SubStep = SubStep }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleleteSubStep(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteSubStepCommand { Id = id }));
        }
    }
}
