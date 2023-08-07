using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface ISubmissionRepository : IGenericRepository<Submission>
    {
        Task<List<Submission>> GetAllPopulatedAsync();
        Task<List<Submission>> GetByContestId(long contestId);
        Task<Submission> GetByIdPopulatedAsync(long id);
    }
}
