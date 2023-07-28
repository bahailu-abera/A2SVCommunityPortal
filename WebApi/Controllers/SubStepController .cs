using Application.Features.SubSteps.Command;
using Application.Features.SubSteps.Dto;
using Application.Features.SubSteps.Query;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/sub-steps")]
    public class SubStepsController : BaseApiController
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetSubSteps()
        {
            return HandleResult(await Mediator.Send(new GetAllSubStepQuery()));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetSubStep(int id)
        {
            return HandleResult(await Mediator.Send(new GetSubStepByIdQuery { Id = id }));
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateSubStep(CreateSubStepDto SubStep)
        {
            return HandleResult(
                await Mediator.Send(new CreateSubStepCommand { SubStep = SubStep })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateSubStep(UpdateSubStepDto SubStep)
        {
            return HandleResult(
                await Mediator.Send(new UpdateSubStepCommand { SubStep = SubStep })
            );
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleleteSubStep(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteSubStepCommand { Id = id }));
        }
    }
}
