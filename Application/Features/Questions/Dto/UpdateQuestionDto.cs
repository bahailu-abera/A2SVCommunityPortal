using Application.Features.Common;

namespace Application.Features.Questions.Dto
{
    public class UpdateQuestionDto : BaseDto, IQuestionDto
    {
        public string Name { get; set; }
        public long ContestId { get; set; }
    }
}
