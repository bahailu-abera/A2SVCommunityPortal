using Domain;
namespace Application.Contracts.Persistence
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        Task<Question> GetByIdAsyncPopulated(long id);
        Task<List<Question>> GetAllAsyncPopulated();
    }
}