namespace Application.Features.Questions.Dto
{
    public class CreateQuestionDto : IQuestionDto
    {
        public string Name { get; set; }
        public long ContestId { get; set; }
    }
}
