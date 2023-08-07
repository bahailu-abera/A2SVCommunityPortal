namespace Domain.Entities
{
    public class QueryableUserInfo
    {
        public int NumberOfContestsParticipatedIn { init; get; }
        public bool IsProfileComplete { init; get; }
        public bool IsInWaitList { init; get; }
        public bool IsAcceptedInWaitList { init; get; }
    }
}
