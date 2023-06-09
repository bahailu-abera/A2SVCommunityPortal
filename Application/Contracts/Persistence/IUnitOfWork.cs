namespace Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        IContestRepository ContestsRepo { get; }
        IApplicationRepository ApplicationRepo { get; }

        INotificationRepository NotificationRepo { get; }
        IGroupRepository GroupRepo { get; }
        Task<int> SaveAsync();
        void Dispose();
    }
}