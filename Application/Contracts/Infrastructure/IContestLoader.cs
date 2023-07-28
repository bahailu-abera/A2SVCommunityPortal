namespace Application.Contracts.Infrastructure
{
    public interface IContestLoader
    {
        public Task LoginAsync();

        public Task<string> GetProblemsPageAsync(long gymId);

        public Task<string> GetStandingsPageAsync(
            long gymId,
            int page = 1,
            bool showUnofficial = false
        );

        public Task<string> GetStatusPageAsync(long gymId, int page = 1);
    }
}
