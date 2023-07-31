using Application.Features.Submissions.Command;
using Application.Features.Submissions.Dto;
using Application.Features.Submissions.Query;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/submissions")]
    public class SubmissionController : BaseApiController
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllSubmissionQuery()));
        }

        [HttpGet("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetSubmission(int id)
        {
            return HandleResult(await Mediator.Send(new GetSubmissionByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubmission(CreateSubmissionDto Submission)
        {
            return HandleResult(
                await Mediator.Send(new CreateSubmissionCommand { Submission = Submission })
            );
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSubmission(UpdateSubmissionDto Submission)
        {
            return HandleResult(
                await Mediator.Send(new UpdateSubmissionCommand { Submission = Submission })
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubmission(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteSubmissionCommand { Id = id }));
        }
    }
}
