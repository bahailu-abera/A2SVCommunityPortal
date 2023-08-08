namespace Application.Features.Contests.Dtos
{
    public class CreateContestDto : IContestDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public long GymId { get; set; }

        public string Link { get; set; }
    }
}
