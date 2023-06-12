using Application.Features.Submissions.Command;
using Application.Features.Submissions.Dto;
using Application.Features.Submissions.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class SubmissionController : BaseApiController
    {
        [HttpGet] //api/Submission
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllSubmissionQuery()));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplication(int id)
        {
            return HandleResult(await Mediator.Send(new GetSubmissionByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplication(CreateSubmissionDto Submission)
        {
            return HandleResult(await Mediator.Send(new CreateSubmissionCommand { Submission = Submission }));
        }


        [HttpPut]
        public async Task<IActionResult> UpdateApplication(UpdateSubmissionDto Submission)
        {
            return HandleResult(await Mediator.Send(new UpdateSubmissionCommand { Submission = Submission }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteSubmissionCommand { Id = id }));
        }
    }
}
