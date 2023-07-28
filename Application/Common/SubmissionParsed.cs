using Domain.Common;

namespace Application.Common
{
    public class SubmissionParsed
    {
        public string Link { get; set; }

        public string Handle { get; set; }

        public string Problem { get; set; }

        public VerdictStatus Verdict { get; set; }

        public DateTime DateTime { get; set; }
    }
}
