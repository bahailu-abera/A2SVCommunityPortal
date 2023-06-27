using Domain;

namespace Application.Contracts.Persistence
{
    public interface IContestRepository : IGenericRepository<Contest>
    {
        Task<Contest> GetContestWithStandings(long Id);
        Task<List<Contest>> GetAllContestWithStandings();
        Task<List<Contest>> GetAllSortedByTime();

        Task<IEnumerable<Contest>> GetAllUpcomingContestAsync();
        Task<IEnumerable<Contest>> GetAllRecentContestAsync();
    }
}
