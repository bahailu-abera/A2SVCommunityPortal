using Application.Features.Common;

using Domain.Common;

namespace Application.Features.Submissions.Dto
{
    public class UpdateSubmissionDto : BaseDto, ISubmissionDto
    {
        public long ContestId { get; set; }
        public string AppUserId { get; set; }
        public long QuestionId { get; set; }
        public string Link { get; set; }
        public DateTime When { get; set; }
        public VerdictStatus Verdict { get; set; }
    }
}
