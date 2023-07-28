using Application.Features.Common;
using Application.Features.Contests.Dto;

namespace Application.Features.Questions.Dto
{
    public class QuestionDto : BaseDto
    {
        public string Name { get; set; }
        public long ContestId { get; set; }
        public ContestDto Contest { get; set; }
    }
}
