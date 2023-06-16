using Domain;

namespace Application.Contracts.Persistence
{
    public interface IStepRepository : IGenericRepository<Step>
    {
        Task<Step> GetByIdWithSubStepsAsync(long id);
        Task<IEnumerable<Step>> GetAllStepsWithSubStepsAsync();
        Task<bool> IsOrderUnique(int Order);
    }
}
