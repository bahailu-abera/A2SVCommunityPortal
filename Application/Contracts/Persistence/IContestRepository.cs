using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IContestRepository : IGenericRepository<Contest>
    {
        Task<Contest> GetContestWithStandingAsync(long id);

        Task<List<Contest>> GetAllContestWithStandingAsync();

        Task<List<Contest>> GetAllSortedByTimeAsync();

        Task<IEnumerable<Contest>> GetAllUpcomingContestAsync();

        Task<IEnumerable<Contest>> GetAllRecentContestAsync();
    }
}
