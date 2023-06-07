namespace Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        IContestRepository ContestsRepo { get; }
        Task<int> SaveAsync();
        void Dispose();
    }
}