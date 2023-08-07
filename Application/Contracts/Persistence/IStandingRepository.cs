using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IStandingRepository : IGenericRepository<Standing>
    {
        Task<List<Standing>> GetStandingsByContestAsync(long contestId);
        Task<List<Standing>> GetStandingsByUserId(string userId);
        int GetStandingsCountByUserId(string userId);
    }
}
