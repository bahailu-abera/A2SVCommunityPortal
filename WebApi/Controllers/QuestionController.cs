using Application.Features.Questions.Command;
using Application.Features.Questions.Dto;
using Application.Features.Questions.Query;

using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/questions")]
    public class QuestionController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllQuestionsQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuestion(int id)
        {
            return HandleResult(await Mediator.Send(new GetQuestionByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion(CreateQuestionDto question)
        {
            return HandleResult(
                await Mediator.Send(new CreateQuestionCommand { Question = question })
            );
        }

        [HttpPut]
        public async Task<IActionResult> UpdateQuestion(UpdateQuestionDto Question)
        {
            return HandleResult(
                await Mediator.Send(new UpdateQuestionCommand { Question = Question })
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteQuestionCommand { Id = id }));
        }
    }
}
