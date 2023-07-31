using Application.Common;
using Application.Features.Common;
using Application.Features.Contests.Dto;
using Application.Features.Questions.Dto;

namespace Application.Features.Submissions.Dto
{
    public class SubmissionDto : BaseDto
    {
        public long ContestId { get; set; }
        public string AppUserId { get; set; }
        public long QuestionId { get; set; }
        public string Link { get; set; }
        public DateTime When { get; set; }
        public string Verdict { get; set; }
        public AppUserDto AppUser { get; set; }
        public ContestDto Contest { get; set; }
        public QuestionDto Question { get; set; }
    }
}
