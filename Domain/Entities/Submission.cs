using Domain.Common;

namespace Domain.Entities
{
    public class Submission : BaseEntity
    {
        public AppUser User { get; set; }
        public string UserId { get; set; }
        public Question Question { get; set; }
        public long QuestionId { get; set; }
        public string Link { get; set; }
        public Contest Contest { get; set; }
        public long ContestId { get; set; }
        public DateTime When { get; set; }
        public VerdictStatus Verdict { get; set; }
    }
}
