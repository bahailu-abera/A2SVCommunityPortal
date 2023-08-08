using Domain.Common;

namespace Domain.Entities
{
    public class Contest : BaseEntity
    {
        public const double ContestStartDayOffset = -7;
        public const double ConstestStartHourOffset = -2;

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public string Link { get; set; }

        public long GymId { get; set; }

        public ICollection<Standing> Standings { get; set; }

        public ICollection<Question> Questions { get; set; }

        public ICollection<Submission> Submissions { get; set; }
    }
}
