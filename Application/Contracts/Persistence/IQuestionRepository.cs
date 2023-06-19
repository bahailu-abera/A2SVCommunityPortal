using Domain;
namespace Application.Contracts.Persistence
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        Task<Question> GetByIdPopulatedAsync(long id);
        Task<List<Question>> GetAllPopulatedAsync();
    }
}
