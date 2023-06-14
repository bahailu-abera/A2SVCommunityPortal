using Domain.Common;

namespace Domain;

public class Submission:BaseEntity
{
    public long ContestId { get; set; }
    public long UserId { get; set; }
    public long QuestionId { get; set; }
    public string Link { get; set; }
    public DateTime When { get; set; }
    public string Verdict { get; set; }
    
    public Contest Contest { get; set; }
    public Question Question { get; set; }
}

