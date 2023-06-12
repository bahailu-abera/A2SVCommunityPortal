namespace Application.Features.Submissions.Dto
{
    public class SubmissionDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Link { get; set; }
    }
}
