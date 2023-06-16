using Application.Features.Contests.Dto;
using Application.Features.Questions.Dto;

namespace Application.Features.Submissions.Dto
{
    public class SubmissionDto
    {
        public long ContestId { get; set; }
        public long UserId { get; set; }
        public long QuestionId { get; set; }
        public string Link { get; set; }
        public DateTime When { get; set; }
        public string Verdict { get; set; }
        public ContestDto Contest { get; set; }
        public QuestionDto Question { get; set; }
    }
}
