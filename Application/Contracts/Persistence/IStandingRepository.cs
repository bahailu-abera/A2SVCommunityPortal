using Domain;

namespace Application.Contracts.Persistence
{
    public interface IStandingRepository : IGenericRepository<Standing>
    {
        Task<List<Standing>> GetStandingsByContestAsync(long contestId);

    }
}