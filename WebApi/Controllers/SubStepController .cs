using Application.Features.SubSteps.Commands;
using Application.Features.SubSteps.Dtos;
using Application.Features.SubSteps.Queries;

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
        public async Task<IActionResult> CreateSubStep(CreateSubStepDto subStep)
        {
            return HandleResult(
                await Mediator.Send(new CreateSubStepCommand { SubStep = subStep })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateSubStep(UpdateSubStepDto subStep)
        {
            return HandleResult(
                await Mediator.Send(new UpdateSubStepCommand { SubStep = subStep })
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
