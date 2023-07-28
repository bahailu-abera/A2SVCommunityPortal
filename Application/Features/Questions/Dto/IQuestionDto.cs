namespace Application.Features.Questions.Dto
{
    public interface IQuestionDto
    {
        public string Name { get; set; }
        public long ContestId { get; set; }
    }
}
