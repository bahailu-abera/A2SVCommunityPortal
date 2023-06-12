namespace Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        IContestRepository ContestsRepo { get; }
        IApplicationRepository ApplicationRepo { get; }
        IWaitlistRepository WaitlistRepo { get; }
        INotificationRepository NotificationRepo { get; }
        IGroupRepository GroupRepo { get; }
        IQuestionRepository QuestionsRepo { get; }
        IStandingRepository StandingsRepo { get; }
        Task<int> SaveAsync();
        void Dispose();
    }
}