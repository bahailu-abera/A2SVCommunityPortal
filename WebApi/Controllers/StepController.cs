using Application.Features.Steps.Command;
using Application.Features.Steps.Dto;
using Application.Features.Steps.Query;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/steps")]
    public class StepsController : BaseApiController
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetSteps()
        {
            return HandleResult(await Mediator.Send(new GetAllStepQuery()));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetStep(int id)
        {
            return HandleResult(await Mediator.Send(new GetStepByIdQuery { Id = id }));
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateStep(CreateStepDto Step)
        {
            return HandleResult(await Mediator.Send(new CreateStepCommand { Step = Step }));
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateStep(UpdateStepDto Step)
        {
            return HandleResult(await Mediator.Send(new UpdateStepCommand { Step = Step }));
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleleteStep(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteStepCommand { Id = id }));
        }
    }
}
