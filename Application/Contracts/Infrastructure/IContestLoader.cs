namespace Application.Contracts.Infrastructure;

public interface IContestLoader
{
    public Task Login();
    public Task<string> GetProblemsPage(long gymId);
    public Task<string> GetStandingsPage(long gymId, int page = 1, bool showUnofficial = false);
    public Task<string> GetStatusPage(long gymId, int page = 1);
}