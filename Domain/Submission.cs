using Domain.Common;

namespace Domain;

public class Submission:BaseEntity
{
    public long Id { get; set; }
    public long ContestId { get; set; }
    public long UserId { get; set; }
    public long ProblemId { get; set; }
    public string Link { get; set; }
    public DateTime When { get; set; }
    public string Verdict { get; set; }
}

