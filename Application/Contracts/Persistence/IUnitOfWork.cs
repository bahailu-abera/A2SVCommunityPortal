namespace Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        IContestRepository ContestsRepo { get; }
        INotificationRepository NotificationRepo { get; }
        IGroupRepository GroupRepo { get; }
        Task<int> SaveAsync();
        void Dispose();
    }
}