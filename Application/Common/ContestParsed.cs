namespace Application.Common
{
    public class ContestParsed
    {
        public List<string> Problems { get; set; }

        public List<SubmissionParsed> Submissions { get; set; }

        public List<StandingParsed> Standings { get; set; }
    }
}
