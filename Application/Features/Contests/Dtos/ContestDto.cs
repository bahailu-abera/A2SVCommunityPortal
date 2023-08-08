namespace Application.Features.Contests.Dtos
{
    public class ContestDto
    {
        public long Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public string Link { get; set; }
    }
}
