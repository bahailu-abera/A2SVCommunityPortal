using Application.Features.Steps.Commands;
using Application.Features.Steps.Dtos;
using Application.Features.Steps.Queries;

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
        public async Task<IActionResult> CreateStep(CreateStepDto step)
        {
            return HandleResult(await Mediator.Send(new CreateStepCommand { Step = step }));
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateStep(UpdateStepDto step)
        {
            return HandleResult(await Mediator.Send(new UpdateStepCommand { Step = step }));
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleleteStep(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteStepCommand { Id = id }));
        }
    }
}
