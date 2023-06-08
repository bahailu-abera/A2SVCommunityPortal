namespace Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        IContestRepository ContestsRepo { get; }
        IApplicationRepository ApplicationRepo { get; }
        IWaitlistRepository WaitlistRepo { get; }


        Task<int> SaveAsync();
        void Dispose();
    }
}