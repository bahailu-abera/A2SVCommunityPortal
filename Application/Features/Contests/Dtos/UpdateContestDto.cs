using Application.Features.Common;

namespace Application.Features.Contests.Dtos
{
    public class UpdateContestDto : BaseDto, IContestDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public string Link { get; set; }

        public long GymId { get; set; }
    }
}
