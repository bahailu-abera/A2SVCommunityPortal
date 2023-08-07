using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        Task<Question> GetByIdPopulatedAsync(long id);
        Task<List<Question>> GetAllPopulatedAsync();
        Task<Question> GetQuestionByNameAndContestId(long contestId, string name);
    }
}
