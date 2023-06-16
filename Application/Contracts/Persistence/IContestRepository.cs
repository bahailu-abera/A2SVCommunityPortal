using Domain;

namespace Application.Contracts.Persistence
{
    public interface IContestRepository : IGenericRepository<Contest>
    {
        Task<Contest> GetContestWithStandings(long Id);
        Task<List<Contest>> GetAllContestWithStandings();

    }
}
