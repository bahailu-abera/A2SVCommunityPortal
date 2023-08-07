using Domain.Common;

namespace Domain.Entities
{
    public class Standing : BaseEntity
    {
        public int Rank { get; set; }
        public int QuestionsSolved { get; set; }
        public Contest Contest { get; set; }
        public long ContestId { get; set; }
        public AppUser User { get; set; }
        public string UserId { get; set; }
    }
}
