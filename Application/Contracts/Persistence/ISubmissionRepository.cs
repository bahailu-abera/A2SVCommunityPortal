using Application.Common;
using Application.Features.Submissions.Dto;
using Domain;

namespace Application.Contracts.Persistence
{
    public interface ISubmissionRepository : IGenericRepository<Submission>
    {
        Task<List<Submission>> GetAllPopulatedAsync();
        Task<Submission> GetByIdPopulatedAsync(long id);
    }
}
